using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace Logging;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures Serilog from the "Serilog" configuration section when present;
    /// otherwise applies sensible console + rolling file defaults.
    /// </summary>
    public static IServiceCollection AddSerilogLogging(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var loggerConfig = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", configuration["ApplicationName"] ?? AppDomain.CurrentDomain.FriendlyName);

        var serilogSection = configuration.GetSection(SerilogLoggingOptions.SectionName);
        if (serilogSection.Exists() && serilogSection.GetChildren().Any())
        {
            loggerConfig.ReadFrom.Configuration(configuration);
        }
        else
        {
            ApplyDefaults(loggerConfig, BindOptions(configuration));
        }

        Log.Logger = loggerConfig.CreateLogger();
        services.AddSerilog(Log.Logger, dispose: true);
        return services;
    }

    /// <summary>
    /// Configures Serilog with defaults or a custom options callback.
    /// </summary>
    public static IServiceCollection AddSerilogLogging(this IServiceCollection services, Action<SerilogLoggingOptions>? configure = null)
    {
        var options = new SerilogLoggingOptions();
        configure?.Invoke(options);

        var loggerConfig = new LoggerConfiguration()
            .Enrich.FromLogContext();

        ApplyDefaults(loggerConfig, options);

        Log.Logger = loggerConfig.CreateLogger();
        services.AddSerilog(Log.Logger, dispose: true);
        return services;
    }

    public static IHostBuilder UseSharedSerilog(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, loggerConfiguration) =>
        {
            loggerConfiguration
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", context.Configuration["ApplicationName"] ?? context.HostingEnvironment.ApplicationName);

            var serilogSection = context.Configuration.GetSection(SerilogLoggingOptions.SectionName);
            if (serilogSection.Exists() && serilogSection.GetChildren().Any())
            {
                loggerConfiguration.ReadFrom.Configuration(context.Configuration);
            }
            else
            {
                ApplyDefaults(loggerConfiguration, BindOptions(context.Configuration));
            }
        });
    }

    private static SerilogLoggingOptions BindOptions(IConfiguration configuration)
    {
        var options = new SerilogLoggingOptions();
        configuration.GetSection("LoggingOptions").Bind(options);
        return options;
    }

    private static void ApplyDefaults(LoggerConfiguration loggerConfig, SerilogLoggingOptions options)
    {
        var level = ParseLevel(options.MinimumLevel);
        loggerConfig.MinimumLevel.Is(level);
        loggerConfig.MinimumLevel.Override("Microsoft", LogEventLevel.Warning);
        loggerConfig.MinimumLevel.Override("System", LogEventLevel.Warning);

        if (options.WriteToConsole)
            loggerConfig.WriteTo.Console();

        if (options.WriteToFile)
        {
            Directory.CreateDirectory(options.LogDirectory);
            var path = Path.Combine(options.LogDirectory, options.FileNamePattern);
            loggerConfig.WriteTo.File(
                path,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: options.RetainedFileCountLimit,
                shared: true);
        }
    }

    private static LogEventLevel ParseLevel(string? level)
        => Enum.TryParse<LogEventLevel>(level, ignoreCase: true, out var parsed)
            ? parsed
            : LogEventLevel.Information;
}
