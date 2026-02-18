namespace ExclusiveApi.Domain.Entities.InvoicesContext;

public class ApprovedInvoicesLog
{
    public int Id { get; set; }
    public string B2CObjectId { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int Month { get; set; }
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}