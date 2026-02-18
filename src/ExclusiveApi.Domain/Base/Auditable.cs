namespace ExclusiveApi.Domain.Base;

/// <summary>
/// Auditable base entity.
/// To be used in classes that need auditable fields and soft delete.
/// </summary>
public class Auditable : IAuditable
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public interface IAuditable
{
}