using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Security;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers JWT bearer authentication + token service.
    /// Reads flat keys: JwtIssuer, JwtAudience, JwtSecretKey, JwtExpirationMinutes.
    /// </summary>
    public static IServiceCollection AddJwtSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var options = JwtOptions.FromConfiguration(configuration);
        services.Configure<JwtOptions>(_ => Copy(options, _));
        return AddJwtCore(services);
    }

    public static IServiceCollection AddJwtSecurity(this IServiceCollection services, Action<JwtOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        services.Configure(configure);
        return AddJwtCore(services);
    }

    public static IServiceCollection AddJwtSecurity(this IServiceCollection services)
    {
        var options = JwtOptions.FromEnvironment();
        services.Configure<JwtOptions>(_ => Copy(options, _));
        return AddJwtCore(services);
    }

    private static void Copy(JwtOptions source, JwtOptions target)
    {
        target.Issuer = source.Issuer;
        target.Audience = source.Audience;
        target.SecretKey = source.SecretKey;
        target.ExpirationMinutes = source.ExpirationMinutes;
    }

    private static IServiceCollection AddJwtCore(IServiceCollection services)
    {
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<Microsoft.Extensions.Options.IOptions<JwtOptions>>((bearerOptions, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                bearerOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();
        return services;
    }
}
