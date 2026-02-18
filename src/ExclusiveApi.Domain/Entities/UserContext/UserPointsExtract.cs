using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.UserContext;

public class UserPointsExtract : Auditable, IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public Guid ImportId { get; set; }

    public decimal Points { get; set; }
    public decimal Variation { get; set; }
    public string ExtractOperationType { get; set; } = null!;
}