namespace Email;

/// <summary>
/// Graph credentials for a single shared org app registration.
/// Referring projects do not register their own Azure apps.
/// Values are typically provided via environment variables or a shared host config section.
/// </summary>
public class GraphEmailOptions
{
    public const string SectionName = "GraphEmail";

    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Sender mailbox UPN or object id (e.g. noreply@contoso.com).
    /// </summary>
    public string SenderUserId { get; set; } = string.Empty;

    public static GraphEmailOptions FromEnvironment() => new()
    {
        TenantId = Environment.GetEnvironmentVariable("GRAPH_TENANT_ID") ?? string.Empty,
        ClientId = Environment.GetEnvironmentVariable("GRAPH_CLIENT_ID") ?? string.Empty,
        ClientSecret = Environment.GetEnvironmentVariable("GRAPH_CLIENT_SECRET") ?? string.Empty,
        SenderUserId = Environment.GetEnvironmentVariable("GRAPH_SENDER_USER_ID") ?? string.Empty
    };
}
