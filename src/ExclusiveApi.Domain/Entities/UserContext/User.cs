using ExclusiveApi.Domain.Base;
using ExclusiveApi.Domain.Entities.Lookups;

namespace ExclusiveApi.Domain.Entities.UserContext
{
    public class User : Auditable, IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
        public string? Rg { get; set; }
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
        public string? Number { get; set; }
        public string? Complement { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UserObjectId { get; set; }
        public bool AcceptedTerms { get; set; }
        public string? UserEmail { get; set; }
        public bool Blocked { get; set; } = true;
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Neighborhood { get; set; }

        public decimal AmountToUpgrade { get; set; }
        public decimal CurrentMonthPoints { get; set; }
        public decimal RegionMeanPoints { get; set; }

        public int? CategoryId { get; set; }
        public UserCategory Category { get; set; } = null!;

        public int? RegionId { get; set; }
        public BrazilRegions? Region { get; set; }
        public IEnumerable<Lojista> Lojas { get; set; } = null!;
        public IEnumerable<UserCampaignExtractPoints> CampaignExtractPoints { get; set; } = null!;
    }
}