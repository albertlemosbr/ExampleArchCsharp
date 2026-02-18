using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.NotificationEvents;

public class UserDevice
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string DeviceId { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
        
    public string? OperatingSystem { get; set; }
}