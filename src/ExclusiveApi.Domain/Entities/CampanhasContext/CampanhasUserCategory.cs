using ExclusiveApi.Domain.Entities.Lookups;

namespace ExclusiveApi.Domain.Entities.CampanhasContext;

public class CampanhasUserCategory
{
    public int CampaignsId { get; set; }
    public int UserCategoriesId { get; set; }
    public Campanhas Campanha { get; set; } = null!;
    public UserCategory UserCategory { get; set; } = null!;
}