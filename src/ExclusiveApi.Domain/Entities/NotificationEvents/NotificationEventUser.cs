using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.NotificationEvents;

public class NotificationEventUser
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public NotificationEvent Event { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public Status Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}

public enum Status
{
    Sent,
    Read,
    NotSent
} 