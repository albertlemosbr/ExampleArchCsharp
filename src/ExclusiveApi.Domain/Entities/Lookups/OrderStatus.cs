using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.Lookups;

public class OrderStatus : BaseLookup
{
    public string? StatusDisplay { get; set; }
    public int OrderStatusTag { get; set; }
    public int? OrderStatusGroupId { get; set; }
    public OrderStatusGroup? OrderStatusGroup { get; set; }
}