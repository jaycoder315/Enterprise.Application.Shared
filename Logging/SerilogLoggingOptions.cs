namespace Logging;

public class SerilogLoggingOptions
{
    public const string SectionName = "Serilog";

    /// <summary>
    /// Log folder path. Defaults to "Logs" under the app base directory.
    /// </summary>
    public string LogDirectory { get; set; } = "Logs";

    /// <summary>
    /// File name pattern. Default: log-.txt (Serilog rolling).
    /// </summary>
    public string FileNamePattern { get; set; } = "log-.txt";

    public string MinimumLevel { get; set; } = "Information";
    public bool WriteToConsole { get; set; } = true;
    public bool WriteToFile { get; set; } = true;
    public int RetainedFileCountLimit { get; set; } = 31;
}
