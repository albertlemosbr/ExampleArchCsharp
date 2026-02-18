using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.CampanhasContext;
using ExclusiveApi.Domain.Entities.Lookups;
using ExclusiveApi.Domain.Entities.UserContext;

namespace ExclusiveApi.Domain.Entities.UserContext;

public class Lojista : Auditable, IEntity
{
	public int Id { get; set; }
	public string Name { get; set; } = null!;
	public string? FantasyName { get; set; }
	public string? Cnpj { get; set; }
	public string? Street { get; set; }
	public string? Number { get; set; }
	public string? City { get; set; }
	public string? State { get; set; }
	public string? PostalCode { get; set; }
	public string? PhoneNumber { get; set; }
	public string? Email { get; set; }
	public string? AccountId { get; set; }
	public string? AccountParentId { get; set; }
	public int? UserId { get; set; }

	public int? CategoryId { get; set; }
	public UserCategory? Category { get; set; }
	public User? Representative { get; set; }
	public IEnumerable<Invoicing> Invoicings { get; set; } = null!;
	public IEnumerable<UserCampaignTerms> UserCampaignAcceptedTerms { get; set; } = null!;
	public IEnumerable<UserCampanhas> Campaigns { get; set; } = null!;
	public string? CustumerGroupName { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string? RecordTypeName { get; set; }

}