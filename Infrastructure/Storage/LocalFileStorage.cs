using Application.Abstractions;

namespace Infrastructure.Storage;

/// <summary>Сохраняет файлы в {webRoot}/uploads/{folder} и отдаёт относительный URL.</summary>
public class LocalFileStorage(string webRootPath) : IFileStorage
{
    public async Task<string> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken ct = default)
    {
        string folderPath = Path.Combine(webRootPath, "uploads", folder);
        Directory.CreateDirectory(folderPath);

        string uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
        string fullPath = Path.Combine(folderPath, uniqueName);

        await using var target = new FileStream(fullPath, FileMode.Create);
        await content.CopyToAsync(target, ct);

        return $"/uploads/{folder}/{uniqueName}";
    }
}
