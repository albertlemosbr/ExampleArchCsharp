using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.CampanhasContext;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities;

public class UserCampaignExtractPoints : Auditable
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CampaignId { get; set; }

    public Campanhas Campanhas { get; set; } = null!;
    public int ItensPromocionais { get; set; }
    public decimal Pontos { get; set; }
    public decimal Desconto { get; set; }
}