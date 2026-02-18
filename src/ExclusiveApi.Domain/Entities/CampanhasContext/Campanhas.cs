using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.Lookups;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.CampanhasContext;

public class Campanhas : Auditable, IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public int? StatusId { get; set; }

    public CampaignStatus CampaignStatus { get; set; } = null!;
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }
    public string? CampanhaPaiId { get; set; }
    public string IdCampanha { get; set; } = null!;

    public decimal MetaCampanha { get; set; }
    public string? Description { get; set; }
    public bool Vigente { get; set; }

    public int? CampaignBenefitId { get; set; }

    public CampaignBenefits? CampaignBenefits { get; set; }

    public string? ImageUrl { get; set; }
    public string? InfoVigencia { get; set; }
    public string? InfoComoParticipar { get; set; }
    public string? InfoProdutosParticipantes { get; set; }
    public string? AreaAbrangencia { get; set; }
    public DateTime PeriodoParticipacaoInicio { get; set; }
    public DateTime PeriodoParticipacaoFim { get; set; }

    public IEnumerable<ProdutosCampanhas> ProdutosCampanhas { get; set; } = new List<ProdutosCampanhas>();
    public IEnumerable<UserCampanhas> UserCampanhas { get; set; } = new List<UserCampanhas>();
    public IEnumerable<UserCampaignTerms> UserCampaignAcceptedTerms { get; set; } = new List<UserCampaignTerms>();
    public IEnumerable<UserCampaignExtractPoints>? UserCampaignExtractPoints { get; set; } =
        new List<UserCampaignExtractPoints>();
    public IEnumerable<CampanhasUserCategory> UserCategories { get; set; } = new List<CampanhasUserCategory>();

    public string GetRemainingTime()
    {
        var diff = EndDate - DateTime.Now;

        var days = diff.Days + 1;

        var months = days / 30;

        if (months > 0)
        {
            return $"{months} {(months == 1 ? "mês" : "meses")}";
        }

        return $"{days} {(days == 1 ? "dia" : "dias")}";
    }
}