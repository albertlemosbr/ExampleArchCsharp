namespace ExclusiveApi.Domain.Entities.UserContext;

public class StoresEmailCodes
{
    public int Id { get; set; }
    public string? CNPJ { get; set; }
    public string? CPF { get; set; }
    public string? Email { get; set; }
    public string? Code { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResendCodeAt { get; set; }
    public DateTime? ValidateCodeAt { get; set; }
    public bool ValidateCode { get; set; } = false;
}