using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public sealed class LocalFileStorage(IConfiguration configuration) : IFileStorage
{
    private readonly string _rootPath = configuration["Storage:RootPath"] ?? "Storage";

    public async Task SaveAsync(Stream content, string path, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_rootPath, path);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, cancellationToken);
    }
}