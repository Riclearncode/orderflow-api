using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Extensions;
using OrderFlow.Application.Common.Models;
using OrderFlow.Application.DTOs.AdminUsers;
using OrderFlow.Application.Services.Interfaces;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminUsersController : ControllerBase
{
    private readonly IAdminUserService _adminUserService;

    public AdminUsersController(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// Get users with search, role/status filter, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AdminUserResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedResult<AdminUserResponse>>>> GetUsers(
        [FromQuery] AdminUserQueryParameters queryParameters,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetUsersAsync(queryParameters, cancellationToken);

        return Ok(ApiResponse<PagedResult<AdminUserResponse>>.Success(result));
    }

    /// <summary>
    /// Get one user by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AdminUserResponse>>> GetUserById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetUserByIdAsync(id, cancellationToken);

        return Ok(ApiResponse<AdminUserResponse>.Success(result));
    }

    /// <summary>
    /// Create an admin, staff, or customer user.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AdminUserResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AdminUserResponse>>> CreateUser(
        AdminUserCreateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.CreateUserAsync(request, cancellationToken);
        var response = ApiResponse<AdminUserResponse>.Success(result, "User created successfully.");

        return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, response);
    }

    /// <summary>
    /// Update basic user information.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AdminUserResponse>>> UpdateUser(
        Guid id,
        AdminUserUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateUserAsync(id, request, cancellationToken);

        return Ok(ApiResponse<AdminUserResponse>.Success(result, "User updated successfully."));
    }

    /// <summary>
    /// Change a user's role.
    /// </summary>
    [HttpPut("{id:guid}/role")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AdminUserResponse>>> ChangeRole(
        Guid id,
        AdminUserChangeRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.ChangeRoleAsync(id, request, cancellationToken);

        return Ok(ApiResponse<AdminUserResponse>.Success(result, "User role updated successfully."));
    }

    /// <summary>
    /// Lock or unlock a user account.
    /// </summary>
    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<AdminUserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<AdminUserResponse>>> ChangeStatus(
        Guid id,
        AdminUserChangeStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentAdminUserId = User.GetUserId();
        var result = await _adminUserService.ChangeStatusAsync(
            id,
            currentAdminUserId,
            request,
            cancellationToken);

        return Ok(ApiResponse<AdminUserResponse>.Success(result, "User status updated successfully."));
    }

    /// <summary>
    /// Soft delete a user account.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        var currentAdminUserId = User.GetUserId();
        await _adminUserService.DeleteUserAsync(id, currentAdminUserId, cancellationToken);

        return Ok(ApiResponse<object>.Success(new { id }, "User deleted successfully."));
    }
}
