using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default)
        => await db.Users.AsNoTracking().ToListAsync(ct);

    public async Task<User?> GetByIdAsync(int id, bool includeTracks = false, CancellationToken ct = default)
    {
        IQueryable<User> query = db.Users;
        if (includeTracks)
            query = query.Include(u => u.Musics);

        return await query.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User?> FindByIdentityAsync(string? email, string? name, CancellationToken ct = default)
    {
        bool hasEmail = !string.IsNullOrEmpty(email);
        bool hasName = !string.IsNullOrEmpty(name);
        if (!hasEmail && !hasName)
            return null;

        return await db.Users.FirstOrDefaultAsync(u =>
            (hasEmail && u.Email == email) ||
            (hasName && (u.Nickname == name || u.FirstName == name)), ct);
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
        => await db.Users.AddAsync(user, ct);

    public void Remove(User user) => db.Users.Remove(user);
}
