using Domain.Entities;

namespace Application.Abstractions;

public interface IGenreRepository
{
    Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken ct = default);
    Task<Genre?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Genre genre, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Genre> genres, CancellationToken ct = default);
    void Remove(Genre genre);
}
