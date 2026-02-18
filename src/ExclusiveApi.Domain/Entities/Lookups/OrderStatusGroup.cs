using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.Lookups;

public class OrderStatusGroup : BaseLookup
{
    public IList<OrderStatus>? OrderStatus { get; set; }
}