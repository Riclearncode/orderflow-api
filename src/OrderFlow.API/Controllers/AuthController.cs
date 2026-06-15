using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.Auth;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new customer account.
    /// </summary>
    /// <remarks>
    /// Customer self-registration only creates Customer users.
    ///
    /// Sample request:
    ///
    ///     POST /api/auth/register
    ///     {
    ///       "email": "new.customer@orderflow.local",
    ///       "password": "Customer@123",
    ///       "fullName": "New Customer"
    ///     }
    ///
    /// Successful response data includes an access token and refresh token.
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);

        return Ok(ApiResponse<AuthResponse>.Success(result, "Register successfully."));
    }

    /// <summary>
    /// Login with email and password.
    /// </summary>
    /// <remarks>
    /// Seed admin account:
    ///
    ///     POST /api/auth/login
    ///     {
    ///       "email": "admin@orderflow.local",
    ///       "password": "Admin@123"
    ///     }
    ///
    /// Use the access token with Swagger Authorize as: Bearer {accessToken}.
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);

        return Ok(ApiResponse<AuthResponse>.Success(result, "Login successfully."));
    }

    /// <summary>
    /// Rotate a valid refresh token and issue a new token pair.
    /// </summary>
    /// <remarks>
    /// The old refresh token is revoked when this endpoint succeeds.
    ///
    ///     POST /api/auth/refresh-token
    ///     {
    ///       "refreshToken": "{refreshToken}"
    ///     }
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> RefreshToken(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshTokenAsync(request, cancellationToken);

        return Ok(ApiResponse<AuthResponse>.Success(result, "Token refreshed successfully."));
    }

    /// <summary>
    /// Revoke a refresh token.
    /// </summary>
    /// <remarks>
    ///     POST /api/auth/revoke-token
    ///     {
    ///       "refreshToken": "{refreshToken}"
    ///     }
    /// </remarks>
    [AllowAnonymous]
    [HttpPost("revoke-token")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> RevokeToken(
        RevokeTokenRequest request,
        CancellationToken cancellationToken)
    {
        await _authService.RevokeTokenAsync(request, cancellationToken);

        return Ok(ApiResponse<object>.Success(new { }, "Refresh token revoked successfully."));
    }

    /// <summary>
    /// Get the authenticated user's profile.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<CurrentUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CurrentUserResponse>>> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _authService.GetCurrentUserAsync(userId, cancellationToken);

        return Ok(ApiResponse<CurrentUserResponse>.Success(result));
    }
}
