using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Database;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString, int commandTimeout = 120)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
        services.AddSingleton<IDapperRepository>(sp =>
            new DapperRepository(sp.GetRequiredService<IDbConnectionFactory>(), commandTimeout));

        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration, string connectionName = "DefaultConnection", int commandTimeout = 120)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(configuration, connectionName));
        services.AddSingleton<IDapperRepository>(sp =>
            new DapperRepository(sp.GetRequiredService<IDbConnectionFactory>(), commandTimeout));

        return services;
    }
}
