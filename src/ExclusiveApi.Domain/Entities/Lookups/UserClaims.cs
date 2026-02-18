using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.Lookups;

public class UserClaims : BaseLookup
{
    public int? UserId { get; set; }
    public string Value { get; set; } = null!;
    public string? Username { get; set; }
}