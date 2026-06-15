using System.Net.Mail;
using Microsoft.Extensions.Options;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Options;
using OrderFlow.Application.DTOs.Auth;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class AuthService : IAuthService
{
    private const int MinimumPasswordLength = 6;

    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;
    private readonly AuthTokenOptions _authTokenOptions;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenGenerator refreshTokenGenerator,
        IOptions<AuthTokenOptions> authTokenOptions)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenGenerator = refreshTokenGenerator;
        _authTokenOptions = authTokenOptions.Value;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        ValidatePassword(request.Password);
        ValidateFullName(request.FullName);

        if (await _authRepository.EmailExistsAsync(email, cancellationToken))
        {
            throw new ConflictException("Email is already registered.");
        }

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(email, passwordHash, request.FullName, UserRole.Customer);
        var cart = new Cart(user.Id);

        await _authRepository.AddUserAsync(user, cancellationToken);
        await _authRepository.AddCartAsync(cart, cancellationToken);
        var response = await CreateAuthResponseAsync(user, cancellationToken);
        await _authRepository.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        ValidateLoginPassword(request.Password);

        var user = await _authRepository.GetUserByEmailAsync(email, cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("Email or password is incorrect.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAppException("User account is inactive.");
        }

        user.MarkLoggedIn();
        var response = await CreateAuthResponseAsync(user, cancellationToken);
        await _authRepository.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<AuthResponse> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var refreshTokenValue = ValidateRefreshTokenValue(request.RefreshToken);
        var tokenHash = _refreshTokenGenerator.HashToken(refreshTokenValue);
        var refreshToken = await _authRepository.GetRefreshTokenByHashAsync(tokenHash, cancellationToken);

        if (refreshToken is null)
        {
            throw new UnauthorizedAppException("Refresh token is invalid.");
        }

        var now = DateTimeOffset.UtcNow;
        if (refreshToken.IsRevoked || refreshToken.IsExpired(now))
        {
            throw new UnauthorizedAppException("Refresh token is invalid or expired.");
        }

        var user = await _authRepository.GetUserByIdAsync(refreshToken.UserId, cancellationToken);
        if (user is null || user.IsDeleted || !user.IsActive)
        {
            throw new UnauthorizedAppException("User account is inactive.");
        }

        var (newRefreshTokenValue, newRefreshTokenHash, newRefreshTokenExpiresAt, newRefreshToken) =
            CreateRefreshToken(user.Id);
        refreshToken.Revoke(newRefreshTokenHash);
        await _authRepository.AddRefreshTokenAsync(newRefreshToken, cancellationToken);

        var accessToken = _jwtTokenGenerator.GenerateToken(user);
        await _authRepository.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            accessToken.AccessToken,
            newRefreshTokenValue,
            "Bearer",
            accessToken.ExpiresAt,
            newRefreshTokenExpiresAt);
    }

    public async Task RevokeTokenAsync(
        RevokeTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var refreshTokenValue = ValidateRefreshTokenValue(request.RefreshToken);
        var tokenHash = _refreshTokenGenerator.HashToken(refreshTokenValue);
        var refreshToken = await _authRepository.GetRefreshTokenByHashAsync(tokenHash, cancellationToken);

        if (refreshToken is null || refreshToken.IsRevoked || refreshToken.IsExpired(DateTimeOffset.UtcNow))
        {
            throw new UnauthorizedAppException("Refresh token is invalid or expired.");
        }

        refreshToken.Revoke();
        await _authRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<CurrentUserResponse> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _authRepository.GetUserByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("Current user was not found.");
        }

        return new CurrentUserResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString());
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var accessToken = _jwtTokenGenerator.GenerateToken(user);
        var (refreshTokenValue, _, refreshTokenExpiresAt, refreshToken) = CreateRefreshToken(user.Id);
        await _authRepository.AddRefreshTokenAsync(refreshToken, cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            accessToken.AccessToken,
            refreshTokenValue,
            "Bearer",
            accessToken.ExpiresAt,
            refreshTokenExpiresAt);
    }

    private (string Value, string Hash, DateTimeOffset ExpiresAt, RefreshToken Entity) CreateRefreshToken(Guid userId)
    {
        var value = _refreshTokenGenerator.GenerateToken();
        var hash = _refreshTokenGenerator.HashToken(value);
        var expirationDays = _authTokenOptions.RefreshTokenExpirationDays > 0
            ? _authTokenOptions.RefreshTokenExpirationDays
            : 7;
        var expiresAt = DateTimeOffset.UtcNow.AddDays(expirationDays);

        return (value, hash, expiresAt, new RefreshToken(userId, hash, expiresAt));
    }

    private static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationAppException("Email is required.");
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();

        try
        {
            _ = new MailAddress(normalizedEmail);
        }
        catch (FormatException)
        {
            throw new ValidationAppException("Email format is invalid.");
        }

        return normalizedEmail;
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationAppException("Password is required.");
        }

        if (password.Length < MinimumPasswordLength)
        {
            throw new ValidationAppException($"Password must be at least {MinimumPasswordLength} characters.");
        }
    }

    private static void ValidateLoginPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new UnauthorizedAppException("Email or password is incorrect.");
        }
    }

    private static void ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ValidationAppException("Full name is required.");
        }
    }

    private static string ValidateRefreshTokenValue(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthorizedAppException("Refresh token is required.");
        }

        return refreshToken.Trim();
    }
}
