using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.CampanhasContext;


namespace ExclusiveApi.Domain.Entities.Lookups;

public class UserCategory : BaseLookup
{
    public decimal AnnualBilling { get; set; }

    public int NextCategoryId { get; set; }

    public IEnumerable<CampanhasUserCategory> Campaigns { get; set; } = new List<CampanhasUserCategory>();
}