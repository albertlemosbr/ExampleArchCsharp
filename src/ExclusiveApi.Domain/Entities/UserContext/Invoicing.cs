using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.UserContext;

public class Invoicing : Auditable
{
    public int Id { get; set; }
    public int LojistaId { get; set; }
    public Lojista Lojista { get; set; } = null!;
    public DateTime InvoiceDate { get; set; }
    
    public decimal InvoiceAmount { get; set; }

    public string? AccountParentId { get; set; }
    public string OrderId { get; set; } = null!;

    public string OrderStatus { get; set; } = null!;
    public string AccountId { get; set; } = null!;
}