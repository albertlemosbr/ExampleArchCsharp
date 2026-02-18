using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.Order;

public class Order
{
	public int Id { get; set; }
	public string SalesForceOrderNumber { get; set; } = null!;
	public string SalesForceAccountId { get; set; } = null!;

	public DateTime? SalesForceEndDate { get; set; }
	public DateTime? SalesForceEffectiveDate { get; set; }
	public DateTime? SalesForceLastModifiedDate { get; set; }
	public DateTime? SalesForceLastReferencedDate { get; set; }

	public string? Type { get; set; } = null;
	public decimal? TotalAmount { get; set; }
	public string? Status { get; set; } = null;
	public string? StatusCode { get; set; } = null;
	public string? PaymentConditionCode { get; set; }
	public string? PaymentMethod { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
	public int? CreatedBy { get; set; } = 1;
	public bool IsDeleted { get; set; } = false;

	public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
	public Lojista? Lojista { get; set; }
}

// public enum EOrderStatusnao exsite 
// {
// 	[Description("Rascunho")]
// 	Rascunho = 1,
// 	[Description("Draft")]
// 	Draft = 1,

// 	[Description("Enviar para Aprovação")]
// 	SendForApproval = 2,

// 	[Description("Aprovação Pendente")]
// 	ApprovalPending = 3,

// 	[Description("Aprovado")]
// 	Approved = 4,

// 	[Description("Enviado")]
// 	Sent = 5,

// 	[Description("Recebido")]
// 	Received = 6,

// 	[Description("Pagamento Aprovado")]
// 	PaymentApproved = 7,

// 	[Description("Faturado")]
// 	Invoiced = 8,

// 	[Description("Pedido em Separação")]
// 	OrderInSeparation = 9,

// 	[Description("Pedido saiu para entrega")]
// 	OrderOutForDelivery = 10,

// 	[Description("Cancelado")]
// 	Canceled = 11,

// 	[Description("Rejeitado")]
// 	Rejected = 12,

// 	[Description("Parcialmente Faturado")]
// 	PartiallyInvoiced = 13,

// 	[Description("Entregue")]
// 	Delivered = 14,

// 	[Description("Parcialmente Entregue")]
// 	PartiallyDelivered = 15,

// 	[Description("Realizado")]
// 	Completed = 16
// }




// public enum EOrderStatusCode
// {
// 	[Description("Rascunho")]
// 	Rascunho = 1,
// 	[Description("Draft")]
// 	Draft = 1,

// 	[Description("Ativo")]
// 	Activated = 2,
// }




// public enum EOrderType
// {
// 	[Description("Venda")]
// 	Sale = 1,

// 	[Description("Bonificação")]
// 	Bonus = 2,

// 	[Description("Material Promocional")]
// 	PromotionalMaterial = 3,

// 	[Description("Troca SAC")]
// 	SACExchange = 4,

// 	[Description("")]
// 	Other = 5,
// }
