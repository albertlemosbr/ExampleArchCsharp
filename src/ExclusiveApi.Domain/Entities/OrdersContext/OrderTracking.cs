using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.Lookups;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.OrdersContext;

public class OrderTracking : Auditable
{
	public int Id { get; set; }
	public string? OrderId { get; set; }

	public int LojistaId { get; set; }
	public decimal Amount { get; set; }

	public int Status { get; set; }

	public Lojista Lojista { get; set; } = null!;
	public OrderStatus OrderStatus { get; set; } = null!;
	public bool IsActive { get; set; }
	public DateTime? EndDate { get; set; }
	public int? OrderStatusGroupId { get; set; }
}