using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public sealed class NotificationLog : BaseEntity
{
    public Guid? UserId { get; private set; }
    public Guid? OrderId { get; private set; }
    public string Channel { get; private set; } = string.Empty;
    public string Recipient { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsSent { get; private set; }
    public DateTimeOffset? SentAt { get; private set; }

    private NotificationLog()
    {
    }

    public NotificationLog(
        string channel,
        string recipient,
        string subject,
        string message,
        Guid? userId = null,
        Guid? orderId = null)
    {
        Channel = Guard.RequiredString(channel, nameof(channel), 50);
        Recipient = Guard.RequiredString(recipient, nameof(recipient), 256);
        Subject = Guard.RequiredString(subject, nameof(subject), 200);
        Message = Guard.RequiredString(message, nameof(message), 2000);
        UserId = userId;
        OrderId = orderId;
    }

    public void MarkSent()
    {
        IsSent = true;
        SentAt = DateTimeOffset.UtcNow;
        MarkUpdated();
    }
}
