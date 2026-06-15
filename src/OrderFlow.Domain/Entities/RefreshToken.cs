using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public sealed class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? ReplacedByTokenHash { get; private set; }
    public bool IsRevoked => RevokedAt.HasValue;

    private RefreshToken()
    {
    }

    public RefreshToken(Guid userId, string tokenHash, DateTimeOffset expiresAt)
    {
        UserId = Guard.NotEmpty(userId, nameof(userId));
        TokenHash = Guard.RequiredString(tokenHash, nameof(tokenHash), 500);

        if (expiresAt <= DateTimeOffset.UtcNow)
        {
            throw new Domain.Exceptions.DomainException("Refresh token expiration must be in the future.");
        }

        ExpiresAt = expiresAt;
    }

    public bool IsExpired(DateTimeOffset now)
    {
        return ExpiresAt <= now;
    }

    public void Revoke(string? replacedByTokenHash = null)
    {
        if (RevokedAt.HasValue)
        {
            return;
        }

        RevokedAt = DateTimeOffset.UtcNow;
        ReplacedByTokenHash = replacedByTokenHash;
        MarkUpdated();
    }
}
