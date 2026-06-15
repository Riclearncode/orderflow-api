using System.Net.Mail;
using OrderFlow.Application.Common.Exceptions;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.AdminUsers;
using OrderFlow.Application.Services.Interfaces;
using OrderFlow.Domain.Entities;
using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Services.Implementations;

public sealed class AdminUserService : IAdminUserService
{
    private const int DefaultPageIndex = 1;
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    private const int MinimumPasswordLength = 6;

    private readonly IAdminUserRepository _adminUserRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AdminUserService(
        IAdminUserRepository adminUserRepository,
        IPasswordHasher passwordHasher)
    {
        _adminUserRepository = adminUserRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<PagedResult<AdminUserResponse>> GetUsersAsync(
        AdminUserQueryParameters queryParameters,
        CancellationToken cancellationToken = default)
    {
        var (pageIndex, pageSize) = NormalizePaging(queryParameters.PageIndex, queryParameters.PageSize);
        var users = await _adminUserRepository.GetPagedAsync(
            queryParameters,
            pageIndex,
            pageSize,
            cancellationToken);

        return PagedResult<AdminUserResponse>.Create(
            users.Items.Select(MapToResponse).ToArray(),
            users.PageIndex,
            users.PageSize,
            users.TotalCount);
    }

    public async Task<AdminUserResponse> GetUserByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await GetExistingUserAsync(id, asNoTracking: true, cancellationToken);
        return MapToResponse(user);
    }

    public async Task<AdminUserResponse> CreateUserAsync(
        AdminUserCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        ValidatePassword(request.Password);
        ValidateFullName(request.FullName);
        ValidateRole(request.Role);

        if (await _adminUserRepository.EmailExistsAsync(email, cancellationToken: cancellationToken))
        {
            throw new ConflictException("Email is already registered.");
        }

        var user = new User(
            email,
            _passwordHasher.Hash(request.Password),
            request.FullName,
            request.Role);

        if (!request.IsActive)
        {
            user.Deactivate();
        }

        await _adminUserRepository.AddAsync(user, cancellationToken);
        await _adminUserRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<AdminUserResponse> UpdateUserAsync(
        Guid id,
        AdminUserUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await GetExistingUserAsync(id, asNoTracking: false, cancellationToken);
        var email = NormalizeEmail(request.Email);
        ValidateFullName(request.FullName);

        if (await _adminUserRepository.EmailExistsAsync(email, id, cancellationToken))
        {
            throw new ConflictException("Email is already registered.");
        }

        user.UpdateAccountInfo(email, request.FullName);
        await _adminUserRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<AdminUserResponse> ChangeRoleAsync(
        Guid id,
        AdminUserChangeRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRole(request.Role);
        var user = await GetExistingUserAsync(id, asNoTracking: false, cancellationToken);

        user.SetRole(request.Role);
        await _adminUserRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<AdminUserResponse> ChangeStatusAsync(
        Guid id,
        Guid currentAdminUserId,
        AdminUserChangeStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCurrentAdminId(currentAdminUserId);
        var user = await GetExistingUserAsync(id, asNoTracking: false, cancellationToken);

        if (user.Id == currentAdminUserId && !request.IsActive)
        {
            throw new ForbiddenAppException("Admin cannot lock their own account.");
        }

        if (request.IsActive)
        {
            user.Activate();
        }
        else
        {
            user.Deactivate();
        }

        await _adminUserRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task DeleteUserAsync(
        Guid id,
        Guid currentAdminUserId,
        CancellationToken cancellationToken = default)
    {
        ValidateCurrentAdminId(currentAdminUserId);
        var user = await GetExistingUserAsync(id, asNoTracking: false, cancellationToken);

        if (user.Id == currentAdminUserId)
        {
            throw new ForbiddenAppException("Admin cannot delete their own account.");
        }

        user.Deactivate();
        user.SoftDelete();

        await _adminUserRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> GetExistingUserAsync(
        Guid id,
        bool asNoTracking,
        CancellationToken cancellationToken)
    {
        ValidateUserId(id);
        var user = await _adminUserRepository.GetByIdAsync(id, asNoTracking, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User was not found.");
        }

        return user;
    }

    private static (int PageIndex, int PageSize) NormalizePaging(int pageIndex, int pageSize)
    {
        var normalizedPageIndex = pageIndex <= 0 ? DefaultPageIndex : pageIndex;
        var normalizedPageSize = pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

        return (normalizedPageIndex, normalizedPageSize);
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

    private static void ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ValidationAppException("Full name is required.");
        }

        if (fullName.Trim().Length > 150)
        {
            throw new ValidationAppException("Full name must be at most 150 characters.");
        }
    }

    private static void ValidateRole(UserRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new ValidationAppException("User role is invalid.");
        }
    }

    private static void ValidateUserId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationAppException("UserId is required.");
        }
    }

    private static void ValidateCurrentAdminId(Guid currentAdminUserId)
    {
        if (currentAdminUserId == Guid.Empty)
        {
            throw new ForbiddenAppException("Current admin user is invalid.");
        }
    }

    private static AdminUserResponse MapToResponse(User user)
    {
        return new AdminUserResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            user.IsActive,
            user.LastLoginAt,
            user.CreatedAt,
            user.UpdatedAt);
    }
}
