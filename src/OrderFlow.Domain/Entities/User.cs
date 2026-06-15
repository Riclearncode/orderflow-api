using OrderFlow.Domain.Common;
using OrderFlow.Domain.Enums;
using OrderFlow.Domain.Exceptions;

namespace OrderFlow.Domain.Entities;

public sealed class User : AuditableEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset? LastLoginAt { get; private set; }

    private User()
    {
    }

    public User(string email, string passwordHash, string fullName, UserRole role)
    {
        Email = NormalizeEmail(email);
        PasswordHash = Guard.RequiredString(passwordHash, nameof(passwordHash), 500);
        FullName = Guard.RequiredString(fullName, nameof(fullName), 150);
        SetRole(role);
    }

    public void UpdateProfile(string fullName)
    {
        FullName = Guard.RequiredString(fullName, nameof(fullName), 150);
        MarkUpdated();
    }

    public void UpdateAccountInfo(string email, string fullName)
    {
        Email = NormalizeEmail(email);
        FullName = Guard.RequiredString(fullName, nameof(fullName), 150);
        MarkUpdated();
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = Guard.RequiredString(passwordHash, nameof(passwordHash), 500);
        MarkUpdated();
    }

    public void SetRole(UserRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new DomainException("User role is invalid.");
        }

        Role = role;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void MarkLoggedIn()
    {
        LastLoginAt = DateTimeOffset.UtcNow;
    }

    private static string NormalizeEmail(string email)
    {
        var normalizedEmail = Guard.RequiredString(email, nameof(email), 256).ToLowerInvariant();
        if (!normalizedEmail.Contains('@', StringComparison.Ordinal))
        {
            throw new DomainException("Email is invalid.");
        }

        return normalizedEmail;
    }
}
