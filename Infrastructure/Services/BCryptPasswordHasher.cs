using Application.Abstractions;

namespace Infrastructure.Services;

public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => global::BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => global::BCrypt.Net.BCrypt.Verify(password, hash);
}
