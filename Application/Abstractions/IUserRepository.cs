using Domain.Entities;

namespace Application.Abstractions;

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, bool includeTracks = false, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    /// <summary>Ищет пользователя по email, нику или имени (любое совпадение).</summary>
    Task<User?> FindByIdentityAsync(string? email, string? name, CancellationToken ct = default);

    Task AddAsync(User user, CancellationToken ct = default);
    void Remove(User user);
}
