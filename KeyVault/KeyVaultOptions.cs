namespace KeyVault;

public class KeyVaultOptions
{
    public const string SectionName = "KeyVault";

    /// <summary>
    /// Key Vault URI, e.g. https://my-vault.vault.azure.net/
    /// </summary>
    public string VaultUri { get; set; } = string.Empty;

    /// <summary>
    /// Optional. When set with TenantId + ClientSecret, uses client credentials.
    /// When empty, uses DefaultAzureCredential (managed identity / VS / Azure CLI).
    /// </summary>
    public string? TenantId { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }

    public static KeyVaultOptions FromEnvironment() => new()
    {
        VaultUri = Environment.GetEnvironmentVariable("KEYVAULT_URI") ?? string.Empty,
        TenantId = Environment.GetEnvironmentVariable("KEYVAULT_TENANT_ID"),
        ClientId = Environment.GetEnvironmentVariable("KEYVAULT_CLIENT_ID"),
        ClientSecret = Environment.GetEnvironmentVariable("KEYVAULT_CLIENT_SECRET")
    };
}
