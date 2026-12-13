using Application.Abstractions;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class AuthService(
    IUserRepository users,
    IUnitOfWork uow,
    IMapper mapper,
    IPasswordHasher hasher) : IAuthService
{
    public async Task<bool> RegisterAsync(AuthDTO dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await users.GetByEmailAsync(email) != null)
            return false;

        var user = mapper.Map<User>(dto);
        user.Email = email;
        user.Password = hasher.Hash(dto.Password);

        await users.AddAsync(user);
        await uow.SaveChangesAsync();

        return true;
    }

    public async Task<AuthenticatedUserDto?> LoginAsync(LoginDTO dto)
    {
        var user = await users.GetByEmailAsync(dto.Email.Trim().ToLower());
        if (user == null || !hasher.Verify(dto.Password, user.Password))
            return null;

        return mapper.Map<AuthenticatedUserDto>(user);
    }

    public async Task RequestMusicianAsync(string? email, string? userName)
    {
        if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(userName))
            return;

        var user = await users.FindByIdentityAsync(email, userName);
        if (user == null)
            return;

        user.IsPendingMusician = true;
        await uow.SaveChangesAsync();
    }
}
