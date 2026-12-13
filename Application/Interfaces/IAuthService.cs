using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<bool> RegisterAsync(AuthDTO dto);
    Task<AuthenticatedUserDto?> LoginAsync(LoginDTO dto);
    Task RequestMusicianAsync(string? email, string? userName);
}
