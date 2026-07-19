using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Options;

namespace KeyVault;

public class AzureKeyVaultSecretProvider : ISecretProvider
{
    private readonly SecretClient _client;

    public AzureKeyVaultSecretProvider(IOptions<KeyVaultOptions> options)
    {
        var settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
        if (string.IsNullOrWhiteSpace(settings.VaultUri))
            throw new InvalidOperationException("KeyVault:VaultUri is required.");

        var credential = CreateCredential(settings);
        _client = new SecretClient(new Uri(settings.VaultUri), credential);
    }

    public async Task<string> GetSecretAsync(string secretName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(secretName);

        var response = await _client.GetSecretAsync(secretName, cancellationToken: cancellationToken);
        return response.Value.Value
            ?? throw new InvalidOperationException($"Secret '{secretName}' has no value.");
    }

    public async Task<IReadOnlyDictionary<string, string>> GetSecretsAsync(IEnumerable<string> secretNames, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(secretNames);

        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in secretNames.Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            result[name] = await GetSecretAsync(name, cancellationToken);
        }

        return result;
    }

    private static Azure.Core.TokenCredential CreateCredential(KeyVaultOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.TenantId)
            && !string.IsNullOrWhiteSpace(options.ClientId)
            && !string.IsNullOrWhiteSpace(options.ClientSecret))
        {
            return new ClientSecretCredential(options.TenantId, options.ClientId, options.ClientSecret);
        }

        return new DefaultAzureCredential();
    }
}
