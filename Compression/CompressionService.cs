using System.IO.Compression;

namespace Compression;

public class CompressionService : ICompressionService
{
    public Task ZipDirectoryAsync(string sourceDirectory, string zipFilePath, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(zipFilePath);

        if (!Directory.Exists(sourceDirectory))
            throw new DirectoryNotFoundException($"Source directory not found: {sourceDirectory}");

        EnsureParentDirectory(zipFilePath);
        if (overwrite && File.Exists(zipFilePath))
            File.Delete(zipFilePath);

        cancellationToken.ThrowIfCancellationRequested();
        ZipFile.CreateFromDirectory(sourceDirectory, zipFilePath, CompressionLevel.Optimal, includeBaseDirectory: false);
        return Task.CompletedTask;
    }

    public async Task ZipFilesAsync(IEnumerable<string> filePaths, string zipFilePath, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filePaths);
        ArgumentException.ThrowIfNullOrWhiteSpace(zipFilePath);

        EnsureParentDirectory(zipFilePath);
        if (overwrite && File.Exists(zipFilePath))
            File.Delete(zipFilePath);

        await using var zipStream = File.Create(zipFilePath);
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: false);

        foreach (var filePath in filePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                continue;

            var entry = archive.CreateEntry(Path.GetFileName(filePath), CompressionLevel.Optimal);
            await using var entryStream = entry.Open();
            await using var fileStream = File.OpenRead(filePath);
            await fileStream.CopyToAsync(entryStream, cancellationToken);
        }
    }

    public async Task<byte[]> ZipToBytesAsync(IEnumerable<(string EntryName, byte[] Content)> entries, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entries);

        using var memory = new MemoryStream();
        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (entryName, content) in entries)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(entryName) || content is null)
                    continue;

                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                await using var entryStream = entry.Open();
                await entryStream.WriteAsync(content, cancellationToken);
            }
        }

        return memory.ToArray();
    }

    public Task UnzipAsync(string zipFilePath, string destinationDirectory, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zipFilePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationDirectory);

        if (!File.Exists(zipFilePath))
            throw new FileNotFoundException("Zip file not found.", zipFilePath);

        Directory.CreateDirectory(destinationDirectory);
        cancellationToken.ThrowIfCancellationRequested();
        ZipFile.ExtractToDirectory(zipFilePath, destinationDirectory, overwrite);
        return Task.CompletedTask;
    }

    public async Task UnzipAsync(Stream zipStream, string destinationDirectory, bool overwrite = true, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(zipStream);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationDirectory);

        Directory.CreateDirectory(destinationDirectory);

        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true);
        foreach (var entry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(entry.Name))
                continue;

            var destinationPath = Path.Combine(destinationDirectory, entry.FullName);
            var directory = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            if (!overwrite && File.Exists(destinationPath))
                continue;

            await using var entryStream = entry.Open();
            await using var fileStream = File.Create(destinationPath);
            await entryStream.CopyToAsync(fileStream, cancellationToken);
        }
    }

    public async Task<IReadOnlyDictionary<string, byte[]>> UnzipToBytesAsync(Stream zipStream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(zipStream);

        var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true);

        foreach (var entry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(entry.Name))
                continue;

            await using var entryStream = entry.Open();
            using var memory = new MemoryStream();
            await entryStream.CopyToAsync(memory, cancellationToken);
            result[entry.FullName] = memory.ToArray();
        }

        return result;
    }

    private static void EnsureParentDirectory(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);
    }
}
