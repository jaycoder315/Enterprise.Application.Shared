using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.Extensions.Options;

namespace Storage;

public class AzureFileShareService : IFileShareService
{
    private readonly ShareServiceClient _serviceClient;
    private readonly string _defaultShareName;

    public AzureFileShareService(IOptions<FileShareOptions> options)
    {
        var settings = options?.Value ?? throw new ArgumentNullException(nameof(options));
        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            throw new InvalidOperationException("FileShare connection string is required.");
        if (string.IsNullOrWhiteSpace(settings.ShareName))
            throw new InvalidOperationException("FileShare share name is required.");

        _serviceClient = new ShareServiceClient(settings.ConnectionString);
        _defaultShareName = settings.ShareName;
    }

    public async Task UploadAsync(string filePath, Stream content, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(content);

        var (directoryPath, _) = SplitPath(filePath);
        await EnsureDirectoryExistsAsync(directoryPath, shareName, cancellationToken);

        var fileClient = GetFileClient(filePath, shareName);
        var length = content.CanSeek ? content.Length : throw new InvalidOperationException("Upload stream must be seekable, or use UploadAsync(byte[]).");

        if (overwrite)
            await fileClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);

        await fileClient.CreateAsync(length, cancellationToken: cancellationToken);
        await fileClient.UploadAsync(content, cancellationToken: cancellationToken);
    }

    public Task UploadAsync(string filePath, byte[] content, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        return UploadAsync(filePath, new MemoryStream(content), shareName, overwrite, cancellationToken);
    }

    public async Task UploadFromLocalPathAsync(string localFilePath, string remoteFilePath, string? shareName = null, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localFilePath);
        await using var stream = File.OpenRead(localFilePath);
        await UploadAsync(remoteFilePath, stream, shareName, overwrite, cancellationToken);
    }

    public async Task<Stream> DownloadAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        var fileClient = GetFileClient(filePath, shareName);
        var response = await fileClient.DownloadAsync(cancellationToken: cancellationToken);
        var memory = new MemoryStream();
        await response.Value.Content.CopyToAsync(memory, cancellationToken);
        memory.Position = 0;
        return memory;
    }

    public async Task<byte[]> DownloadBytesAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        await using var stream = await DownloadAsync(filePath, shareName, cancellationToken);
        if (stream is MemoryStream ms)
            return ms.ToArray();

        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy, cancellationToken);
        return copy.ToArray();
    }

    public async Task DownloadToLocalPathAsync(string remoteFilePath, string localFilePath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localFilePath);

        var directory = Path.GetDirectoryName(localFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        await using var remote = await DownloadAsync(remoteFilePath, shareName, cancellationToken);
        await using var local = File.Create(localFilePath);
        await remote.CopyToAsync(local, cancellationToken);
    }

    public async Task DeleteFileAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        var fileClient = GetFileClient(filePath, shareName);
        await fileClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }

    public async Task<bool> FileExistsAsync(string filePath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        var fileClient = GetFileClient(filePath, shareName);
        return await fileClient.ExistsAsync(cancellationToken);
    }

    public Task CreateDirectoryAsync(string directoryPath, string? shareName = null, CancellationToken cancellationToken = default)
        => EnsureDirectoryExistsAsync(NormalizeDirectoryPath(directoryPath), shareName, cancellationToken);

    public async Task DeleteDirectoryAsync(string directoryPath, string? shareName = null, bool recursive = false, CancellationToken cancellationToken = default)
    {
        var share = GetShareClient(shareName);
        var directory = share.GetDirectoryClient(NormalizeDirectoryPath(directoryPath));

        if (!recursive)
        {
            await directory.DeleteIfExistsAsync(cancellationToken: cancellationToken);
            return;
        }

        await DeleteDirectoryRecursiveAsync(directory, cancellationToken);
    }

    public async Task<bool> DirectoryExistsAsync(string directoryPath, string? shareName = null, CancellationToken cancellationToken = default)
    {
        var share = GetShareClient(shareName);
        var directory = share.GetDirectoryClient(NormalizeDirectoryPath(directoryPath));
        return await directory.ExistsAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FileShareItem>> ListAsync(string? directoryPath = null, string? shareName = null, CancellationToken cancellationToken = default)
    {
        var share = GetShareClient(shareName);
        var directory = string.IsNullOrWhiteSpace(directoryPath)
            ? share.GetRootDirectoryClient()
            : share.GetDirectoryClient(NormalizeDirectoryPath(directoryPath));

        var items = new List<FileShareItem>();
        await foreach (ShareFileItem item in directory.GetFilesAndDirectoriesAsync(cancellationToken: cancellationToken))
        {
            var path = string.IsNullOrWhiteSpace(directoryPath)
                ? item.Name
                : $"{NormalizeDirectoryPath(directoryPath).TrimEnd('/')}/{item.Name}";

            items.Add(new FileShareItem
            {
                Name = item.Name,
                Path = path.Replace('\\', '/'),
                IsDirectory = item.IsDirectory,
                Size = item.FileSize
            });
        }

        return items;
    }

    private ShareClient GetShareClient(string? shareName)
        => _serviceClient.GetShareClient(string.IsNullOrWhiteSpace(shareName) ? _defaultShareName : shareName);

    private ShareFileClient GetFileClient(string filePath, string? shareName)
    {
        var (directoryPath, fileName) = SplitPath(filePath);
        var share = GetShareClient(shareName);
        var directory = string.IsNullOrWhiteSpace(directoryPath)
            ? share.GetRootDirectoryClient()
            : share.GetDirectoryClient(directoryPath);
        return directory.GetFileClient(fileName);
    }

    private async Task EnsureDirectoryExistsAsync(string directoryPath, string? shareName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
            return;

        var share = GetShareClient(shareName);
        var parts = directoryPath.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        var current = share.GetRootDirectoryClient();

        foreach (var part in parts)
        {
            current = current.GetSubdirectoryClient(part);
            await current.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        }
    }

    private static async Task DeleteDirectoryRecursiveAsync(ShareDirectoryClient directory, CancellationToken cancellationToken)
    {
        await foreach (ShareFileItem item in directory.GetFilesAndDirectoriesAsync(cancellationToken: cancellationToken))
        {
            if (item.IsDirectory)
                await DeleteDirectoryRecursiveAsync(directory.GetSubdirectoryClient(item.Name), cancellationToken);
            else
                await directory.DeleteFileAsync(item.Name, cancellationToken);
        }

        await directory.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }

    private static (string DirectoryPath, string FileName) SplitPath(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var normalized = filePath.Replace('\\', '/').Trim('/');
        var index = normalized.LastIndexOf('/');
        if (index < 0)
            return (string.Empty, normalized);

        return (normalized[..index], normalized[(index + 1)..]);
    }

    private static string NormalizeDirectoryPath(string directoryPath)
        => directoryPath.Replace('\\', '/').Trim('/');
}
