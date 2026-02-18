using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.CampanhasContext;

public class UserCampaignTerms : Auditable
{
    public int LojistaId { get; set; }
        
    public int CampaignId { get; set; }
        
    public string? Cnpj { get; set; }
    public Lojista Lojista { get; set; } = null!;
    public Campanhas Campanha { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Id { get; set; }
}