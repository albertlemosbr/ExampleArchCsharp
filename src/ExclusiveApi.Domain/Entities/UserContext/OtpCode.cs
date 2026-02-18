using ExclusiveApi.Domain.Base;

namespace ExclusiveApi.Domain.Entities.UserContext
{
    public class OtpCode : Auditable
    {
        public string Username { get; set; } = null!;
        public string Code { get; set; } = null!;
        public DateTime OtpCodeExpirationDate { get; set; }
        public bool Verified { get; set; }
    }
}
