namespace Application.Abstractions;

public interface IFileStorage
{
    /// <summary>Сохраняет файл и возвращает публичный URL вида /uploads/{folder}/{name}.</summary>
    Task<string> SaveAsync(Stream content, string originalFileName, string folder, CancellationToken ct = default);
}
