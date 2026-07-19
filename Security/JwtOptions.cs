namespace Security;

public class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Signing key. Prefer Key Vault / env var — do not commit real values.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 60;

    public static JwtOptions FromConfiguration(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        return new JwtOptions
        {
            Issuer = FirstNonEmpty(configuration["JwtIssuer"], Env("JwtIssuer")) ?? string.Empty,
            Audience = FirstNonEmpty(configuration["JwtAudience"], Env("JwtAudience")) ?? string.Empty,
            SecretKey = FirstNonEmpty(configuration["JwtSecretKey"], Env("JwtSecretKey")) ?? string.Empty,
            ExpirationMinutes = int.TryParse(FirstNonEmpty(configuration["JwtExpirationMinutes"], Env("JwtExpirationMinutes")), out var mins)
                ? mins
                : 60
        };
    }

    public static JwtOptions FromEnvironment() => new()
    {
        Issuer = Env("JwtIssuer") ?? string.Empty,
        Audience = Env("JwtAudience") ?? string.Empty,
        SecretKey = Env("JwtSecretKey") ?? string.Empty,
        ExpirationMinutes = int.TryParse(Env("JwtExpirationMinutes"), out var mins) ? mins : 60
    };

    private static string? Env(string name) => Environment.GetEnvironmentVariable(name);

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}
