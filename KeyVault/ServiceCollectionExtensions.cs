using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KeyVault;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKeyVaultSecrets(this IServiceCollection services)
    {
        services.Configure<KeyVaultOptions>(_ =>
        {
            var fromEnv = KeyVaultOptions.FromEnvironment();
            _.VaultUri = fromEnv.VaultUri;
            _.TenantId = fromEnv.TenantId;
            _.ClientId = fromEnv.ClientId;
            _.ClientSecret = fromEnv.ClientSecret;
        });
        services.AddSingleton<ISecretProvider, AzureKeyVaultSecretProvider>();
        return services;
    }

    public static IServiceCollection AddKeyVaultSecrets(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(KeyVaultOptions.SectionName);
        if (section.Exists())
            services.Configure<KeyVaultOptions>(section);
        else
            return AddKeyVaultSecrets(services);

        services.AddSingleton<ISecretProvider, AzureKeyVaultSecretProvider>();
        return services;
    }

    public static IServiceCollection AddKeyVaultSecrets(this IServiceCollection services, Action<KeyVaultOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        services.Configure(configure);
        services.AddSingleton<ISecretProvider, AzureKeyVaultSecretProvider>();
        return services;
    }
}

public static class ConfigurationBuilderExtensions
{
    /// <summary>
    /// Loads selected secrets from Key Vault into configuration at startup.
    /// Secret names with "--" are mapped to ":" hierarchy (e.g. FileShare--ConnectionString).
    /// </summary>
    public static IConfigurationBuilder AddAzureKeyVaultSecrets(
        this IConfigurationBuilder builder,
        string vaultUri,
        params string[] secretNames)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(vaultUri);
        if (secretNames is null || secretNames.Length == 0)
            throw new ArgumentException("At least one secret name is required.", nameof(secretNames));

        var client = new SecretClient(new Uri(vaultUri), new DefaultAzureCredential());
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (var name in secretNames.Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            var secret = client.GetSecret(name);
            values[name.Replace("--", ":")] = secret.Value.Value;
        }

        builder.AddInMemoryCollection(values);
        return builder;
    }
}
