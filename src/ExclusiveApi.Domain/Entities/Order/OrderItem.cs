
namespace ExclusiveApi.Domain.Entities.Order;

public class OrderItem
{
	public int Id { get; set; }
	public string SalesForceOrderItemId { get; set; } = null!;
	public string SalesForceOrderNumber { get; set; } = null!;
	public string SalesForceProductId { get; set; } = null!;
	public string? ProductName { get; set; } = null;
	public decimal? Quantity { get; set; } = null;
	public decimal? UnitPrice { get; set; } = null;
	public decimal? TotalPrice { get; set; } = null;
	public string? Status { get; set; }
	public string? InvoiceStatus1 { get; set; } = null;
	public string? InvoiceStatus2 { get; set; } = null;
	public string? InvoiceNumber1 { get; set; } = null;
	public string? InvoiceNumber2 { get; set; } = null;
	public decimal? InvoicedItemsQuantity1 { get; set; }
	public decimal? InvoicedItemsQuantity2 { get; set; }
	public DateTime? InvoiceIssueDate1 { get; set; } = null;
	public DateTime? InvoiceIssueDate2 { get; set; } = null;
	public DateTime? ReceiptDate1 { get; set; } = null;
	public DateTime? ReceiptDate2 { get; set; } = null;
	public string? Segment { get; set; } = null;
	public string? ItemCode { get; set; } = null;
	public decimal? UnitPriceDiscounted { get; set; }
	public decimal? ProductWeightWithoutPackaging { get; set; }
	public decimal? TotalNet { get; set; }
	public decimal? NetInvoice1 { get; set; }
	public decimal? NetInvoice2 { get; set; }
	public decimal? TotalInvoice { get; set; }
	public DateTime? UpdatedAt { get; set; } = null;
	public Order Order { get; set; } = null!;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public int CreatedBy { get; set; } = 1;
	public bool IsDeleted { get; set; }
}

// public enum EOrderItemStatus
// {

// 	[Description("Parcialmente Entregue")]
// 	PartiallyDelivered = 1,

// 	[Description("Faturado")]
// 	Invoiced = 2,

// 	[Description("Parcialmente Faturado")]
// 	PartiallyInvoiced = 3,

// 	[Description("Entregue")]
// 	Delivered = 4,

// 	[Description("")]
// 	Other = 5,
// }

// public enum EOrderItemInvoiceStatus
// {
// 	[Description("Faturado")]
// 	Invoiced = 1,

// 	[Description("Entregue")]
// 	Delivered = 2,
// }