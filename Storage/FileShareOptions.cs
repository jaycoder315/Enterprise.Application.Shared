namespace Storage;

public class FileShareOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string ShareName { get; set; } = string.Empty;

    public static FileShareOptions FromConfiguration(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        return new FileShareOptions
        {
            ConnectionString = FirstNonEmpty(configuration["FileShareConnectionString"], Env("FileShareConnectionString")) ?? string.Empty,
            ShareName = FirstNonEmpty(configuration["FileShareName"], Env("FileShareName")) ?? string.Empty
        };
    }

    public static FileShareOptions FromEnvironment() => new()
    {
        ConnectionString = Env("FileShareConnectionString") ?? string.Empty,
        ShareName = Env("FileShareName") ?? string.Empty
    };

    private static string? Env(string name) => Environment.GetEnvironmentVariable(name);

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
}
