namespace Compression;

public interface ICompressionService
{
    Task ZipDirectoryAsync(string sourceDirectory, string zipFilePath, bool overwrite = true, CancellationToken cancellationToken = default);
    Task ZipFilesAsync(IEnumerable<string> filePaths, string zipFilePath, bool overwrite = true, CancellationToken cancellationToken = default);
    Task<byte[]> ZipToBytesAsync(IEnumerable<(string EntryName, byte[] Content)> entries, CancellationToken cancellationToken = default);
    Task UnzipAsync(string zipFilePath, string destinationDirectory, bool overwrite = true, CancellationToken cancellationToken = default);
    Task UnzipAsync(Stream zipStream, string destinationDirectory, bool overwrite = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, byte[]>> UnzipToBytesAsync(Stream zipStream, CancellationToken cancellationToken = default);
}
