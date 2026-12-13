using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenreRepository(AppDbContext db) : IGenreRepository
{
    public async Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken ct = default)
        => await db.Genres.AsNoTracking().ToListAsync(ct);

    public async Task<Genre?> GetByIdAsync(int id, CancellationToken ct = default)
        => await db.Genres.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task AddAsync(Genre genre, CancellationToken ct = default)
        => await db.Genres.AddAsync(genre, ct);

    public async Task AddRangeAsync(IEnumerable<Genre> genres, CancellationToken ct = default)
        => await db.Genres.AddRangeAsync(genres, ct);

    public void Remove(Genre genre) => db.Genres.Remove(genre);
}
