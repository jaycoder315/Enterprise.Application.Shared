namespace Storage;

public class FileShareItem
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
    public long? Size { get; set; }
    public DateTimeOffset? LastModified { get; set; }
}
