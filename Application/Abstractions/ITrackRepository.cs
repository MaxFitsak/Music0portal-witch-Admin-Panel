using Domain.Entities;

namespace Application.Abstractions;

public record TrackQuery(
    int? GenreId,
    string? Artist,
    string? Search,
    string SortOrder,
    int Page,
    int PageSize);

public interface ITrackRepository
{
    Task<IReadOnlyList<Track>> GetAllAsync(CancellationToken ct = default);
    Task<Track?> GetByIdAsync(int id, bool includeRelations = false, CancellationToken ct = default);

    /// <summary>Фильтрация, сортировка и пагинация выполняются на стороне БД.</summary>
    Task<(IReadOnlyList<Track> Items, int Total)> SearchAsync(TrackQuery query, CancellationToken ct = default);

    Task<IReadOnlyList<string>> GetArtistsAsync(CancellationToken ct = default);

    Task AddAsync(Track track, CancellationToken ct = default);
    void Remove(Track track);
}
