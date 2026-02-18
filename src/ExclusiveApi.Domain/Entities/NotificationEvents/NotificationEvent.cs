namespace ExclusiveApi.Domain.Entities.NotificationEvents;

public class NotificationEvent
{
    public int Id { get; set; }
    public string Event { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Message { get; set; } = null!;
    public string? LinkCTA { get; set; }
    public string? ButtonCTA { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDelete { get; set; } = false;        
    public string? RawJson { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Sent;
    public string? CreatedBy { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageBlobName { get; set; }
} 