using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Storage;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Azure File Share using flat keys:
    /// FileShareConnectionString, FileShareName.
    /// </summary>
    public static IServiceCollection AddFileShare(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var options = FileShareOptions.FromConfiguration(configuration);
        services.Configure<FileShareOptions>(_ =>
        {
            _.ConnectionString = options.ConnectionString;
            _.ShareName = options.ShareName;
        });
        services.AddSingleton<IFileShareService, AzureFileShareService>();
        return services;
    }

    public static IServiceCollection AddFileShare(this IServiceCollection services)
    {
        var options = FileShareOptions.FromEnvironment();
        services.Configure<FileShareOptions>(_ =>
        {
            _.ConnectionString = options.ConnectionString;
            _.ShareName = options.ShareName;
        });
        services.AddSingleton<IFileShareService, AzureFileShareService>();
        return services;
    }

    public static IServiceCollection AddFileShare(this IServiceCollection services, Action<FileShareOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        services.Configure(configure);
        services.AddSingleton<IFileShareService, AzureFileShareService>();
        return services;
    }
}
