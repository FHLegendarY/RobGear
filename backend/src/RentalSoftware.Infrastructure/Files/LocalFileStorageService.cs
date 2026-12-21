using RentalSoftware.Application.Common.Interfaces;

namespace RentalSoftware.Infrastructure.Files;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(string rootPath)
    {
        _rootPath = rootPath;
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream content, string originalFileName, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalFileName);
        var storedName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(_rootPath, storedName);

        await using var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 81920, useAsync: true);
        await content.CopyToAsync(fs, ct);
        await fs.FlushAsync(ct);

        return storedName;
    }

    public Task<Stream> OpenReadAsync(string fileName, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_rootPath, fileName);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File '{fileName}' not found.", fullPath);
        }

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 81920, useAsync: true);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string fileName, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_rootPath, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return Task.CompletedTask;
    }

    public bool Exists(string fileName) =>
        File.Exists(Path.Combine(_rootPath, fileName));
}