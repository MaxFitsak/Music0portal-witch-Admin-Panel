using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TrackRepository(AppDbContext db) : ITrackRepository
{
    public async Task<IReadOnlyList<Track>> GetAllAsync(CancellationToken ct = default)
        => await db.Tracks
            .AsNoTracking()
            .Include(t => t.Genres)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<Track?> GetByIdAsync(int id, bool includeRelations = false, CancellationToken ct = default)
    {
        IQueryable<Track> query = db.Tracks;
        if (includeRelations)
            query = query.Include(t => t.Genres);

        return await query.FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<(IReadOnlyList<Track> Items, int Total)> SearchAsync(TrackQuery q, CancellationToken ct = default)
    {
        IQueryable<Track> query = db.Tracks.AsNoTracking();

        if (q.GenreId is int genreId)
            query = query.Where(t => t.Genres.Any(g => g.Id == genreId));

        if (!string.IsNullOrWhiteSpace(q.Artist))
        {
            var artist = q.Artist;
            query = query.Where(t => t.Artist == artist);
        }

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            // SQLite приводит к нижнему регистру (lower/LIKE) только ASCII, кириллица бы не искалась
            // без учёта регистра. Поэтому сопоставляем название в памяти, но только по двум колонкам
            // (Id, Title), а саму выборку, сортировку и пагинацию оставляем на стороне БД.
            var needle = q.Search.Trim().ToLower();
            var candidates = await query.Select(t => new { t.Id, t.Title }).ToListAsync(ct);
            var ids = candidates
                .Where(c => c.Title.ToLower().Contains(needle))
                .Select(c => c.Id)
                .ToList();

            query = query.Where(t => ids.Contains(t.Id));
        }

        query = q.SortOrder switch
        {
            "date_asc"    => query.OrderBy(t => t.CreatedAt),
            "title_asc"   => query.OrderBy(t => t.Title),
            "title_desc"  => query.OrderByDescending(t => t.Title),
            "artist_asc"  => query.OrderBy(t => t.Artist),
            "artist_desc" => query.OrderByDescending(t => t.Artist),
            _             => query.OrderByDescending(t => t.CreatedAt)
        };

        int total = await query.CountAsync(ct);

        var items = await query
            .Include(t => t.Genres)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<IReadOnlyList<string>> GetArtistsAsync(CancellationToken ct = default)
        => await db.Tracks
            .AsNoTracking()
            .Where(t => t.Artist != "")
            .Select(t => t.Artist)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync(ct);

    public async Task AddAsync(Track track, CancellationToken ct = default)
        => await db.Tracks.AddAsync(track, ct);

    public void Remove(Track track) => db.Tracks.Remove(track);
}
