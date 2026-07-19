using Microsoft.Extensions.DependencyInjection;

namespace Compression;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCompression(this IServiceCollection services)
    {
        services.AddSingleton<ICompressionService, CompressionService>();
        return services;
    }
}
