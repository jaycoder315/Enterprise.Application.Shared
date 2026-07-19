using System.Security.Claims;

namespace Security;

public interface IJwtTokenService
{
    string CreateToken(IEnumerable<Claim> claims, TimeSpan? lifetime = null);
    string CreateToken(string subject, IEnumerable<string>? roles = null, IDictionary<string, string>? additionalClaims = null, TimeSpan? lifetime = null);
}
