using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Configuration;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Binds flat root-level keys to TOptions (no section name).
    /// Example: property ApiUrl reads "ApiUrl" from appsettings.json.
    /// </summary>
    public static IServiceCollection AddConfiguredOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.Configure<TOptions>(configuration);
        return services;
    }

    /// <summary>
    /// Optional: bind from a named section when you want grouping.
    /// </summary>
    public static IServiceCollection AddConfiguredOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);

        services.Configure<TOptions>(configuration.GetSection(sectionName));
        return services;
    }

    public static IServiceCollection AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddOptions<TOptions>()
            .Bind(configuration)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);

        services.AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}

public static class ConfigurationExtensions
{
    public static TOptions GetRequiredOptions<TOptions>(this IConfiguration configuration)
        where TOptions : class, new()
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var options = configuration.Get<TOptions>()
            ?? throw new InvalidOperationException($"Could not bind configuration to {typeof(TOptions).Name}.");

        return options;
    }

    public static string GetRequiredValue(this IConfiguration configuration, string key)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return configuration[key]
            ?? throw new InvalidOperationException($"Configuration key '{key}' is required.");
    }

    public static string GetRequiredConnectionString(this IConfiguration configuration, string name = "DefaultConnection")
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Connection string '{name}' is required.");
    }
}
