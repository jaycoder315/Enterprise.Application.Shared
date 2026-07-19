namespace Storage;

public interface IFileShareService
{
    Task UploadAsync(string filePath, Stream content, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default);
    Task UploadAsync(string filePath, byte[] content, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default);
    Task UploadFromLocalPathAsync(string localFilePath, string remoteFilePath, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default);

    Task<Stream> DownloadAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default);
    Task<byte[]> DownloadBytesAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default);
    Task DownloadToLocalPathAsync(string remoteFilePath, string localFilePath, string? shareName = null, CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default);
    Task<bool> FileExistsAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default);

    Task CreateDirectoryAsync(string directoryPath, string? shareName = null, CancellationToken cancellationToken = default);
    Task DeleteDirectoryAsync(string directoryPath, string? shareName = null, bool recursive = false, CancellationToken cancellationToken = default);
    Task<bool> DirectoryExistsAsync(string directoryPath, string? shareName = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FileShareItem>> ListAsync(string? directoryPath = null, string? shareName = null, CancellationToken cancellationToken = default);
}
