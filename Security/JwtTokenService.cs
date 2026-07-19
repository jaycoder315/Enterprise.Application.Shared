using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Security;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;
    private readonly SigningCredentials _credentials;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        ValidateOptions(_options);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        _credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    public string CreateToken(string subject, IEnumerable<string>? roles = null, IDictionary<string, string>? additionalClaims = null, TimeSpan? lifetime = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, subject),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        if (roles is not null)
        {
            claims.AddRange(roles
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Select(r => new Claim(ClaimTypes.Role, r)));
        }

        if (additionalClaims is not null)
        {
            claims.AddRange(additionalClaims
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Key))
                .Select(kv => new Claim(kv.Key, kv.Value ?? string.Empty)));
        }

        return CreateToken(claims, lifetime);
    }

    public string CreateToken(IEnumerable<Claim> claims, TimeSpan? lifetime = null)
    {
        ArgumentNullException.ThrowIfNull(claims);

        var expires = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromMinutes(_options.ExpirationMinutes));
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: _credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static void ValidateOptions(JwtOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SecretKey) || options.SecretKey.Length < 32)
            throw new InvalidOperationException("Jwt:SecretKey is required and must be at least 32 characters.");
        if (string.IsNullOrWhiteSpace(options.Issuer))
            throw new InvalidOperationException("Jwt:Issuer is required.");
        if (string.IsNullOrWhiteSpace(options.Audience))
            throw new InvalidOperationException("Jwt:Audience is required.");
    }
}
