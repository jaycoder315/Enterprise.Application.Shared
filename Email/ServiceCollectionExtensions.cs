using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Email;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Graph email using environment variables:
    /// GRAPH_TENANT_ID, GRAPH_CLIENT_ID, GRAPH_CLIENT_SECRET, GRAPH_SENDER_USER_ID.
    /// Referring projects do not need their own Azure app registration.
    /// </summary>
    public static IServiceCollection AddGraphEmail(this IServiceCollection services)
    {
        services.Configure<GraphEmailOptions>(_ =>
        {
            var fromEnv = GraphEmailOptions.FromEnvironment();
            _.TenantId = fromEnv.TenantId;
            _.ClientId = fromEnv.ClientId;
            _.ClientSecret = fromEnv.ClientSecret;
            _.SenderUserId = fromEnv.SenderUserId;
        });
        services.AddSingleton<IEmailSender, GraphEmailSender>();
        return services;
    }

    /// <summary>
    /// Registers Graph email from configuration section "GraphEmail" when present;
    /// otherwise falls back to environment variables.
    /// </summary>
    public static IServiceCollection AddGraphEmail(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(GraphEmailOptions.SectionName);
        if (section.Exists())
            services.Configure<GraphEmailOptions>(section);
        else
            return AddGraphEmail(services);

        services.AddSingleton<IEmailSender, GraphEmailSender>();
        return services;
    }

    public static IServiceCollection AddGraphEmail(this IServiceCollection services, Action<GraphEmailOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        services.Configure(configure);
        services.AddSingleton<IEmailSender, GraphEmailSender>();
        return services;
    }
}
