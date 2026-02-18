using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.CampanhasContext;


namespace ExclusiveApi.Domain.Entities.UserContext;

public class UserCampanhas : Auditable
{
    public int CampanhaId { get; set; }
    public Campanhas Campanha { get; set; } = null!;
    public int LojistaId { get; set; }
    public Lojista Lojista { get; set; } = null!;

    /// <summary>
    /// Sets or Gets the account campaign target. This value is comming from Salesforce MembroCampanha object.
    /// Meta_Conta__c
    /// </summary>
    public decimal AccountTarget { get; set; }

    /// <summary>
    /// Percentage of Account Target achieved by user.
    /// Percentual_Atingido__c
    /// </summary>
    public double PercentageTargetAchieved { get; set; }

    /// <summary>
    /// Gets or Sets the account total achieved from Salesforce.
    /// Realizado_Conta__c
    /// </summary>
    public decimal TotalTargetAchieved { get; set; }

}