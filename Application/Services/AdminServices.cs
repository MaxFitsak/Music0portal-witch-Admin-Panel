using Application.Abstractions;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class UserAdminService(IUserRepository users, IUnitOfWork uow, IMapper mapper) : IUserAdminService
{
    public async Task<List<UserAdminDto>> GetAllAsync()
        => mapper.Map<List<UserAdminDto>>(await users.GetAllAsync());

    public async Task<UserAdminDto?> GetByIdAsync(int id)
    {
        var user = await users.GetByIdAsync(id);
        return user is null ? null : mapper.Map<UserAdminDto>(user);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await users.GetByIdAsync(id, includeTracks: true);
        if (user is null) return false;

        users.Remove(user);
        await uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ApproveMusicianAsync(int id)
    {
        var user = await users.GetByIdAsync(id);
        if (user is null) return false;

        user.Role = UserRole.Musician;
        user.IsPendingMusician = false;
        await uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectMusicianAsync(int id)
    {
        var user = await users.GetByIdAsync(id);
        if (user is null) return false;

        user.IsPendingMusician = false;
        await uow.SaveChangesAsync();
        return true;
    }
}

public class TrackAdminService(ITrackRepository tracks, IUnitOfWork uow, IMapper mapper) : ITrackAdminService
{
    public async Task<List<TrackDto>> GetAllAsync()
        => mapper.Map<List<TrackDto>>(await tracks.GetAllAsync());

    public async Task<TrackDto?> GetByIdAsync(int id)
    {
        var track = await tracks.GetByIdAsync(id, includeRelations: true);
        return track is null ? null : mapper.Map<TrackDto>(track);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var track = await tracks.GetByIdAsync(id, includeRelations: true);
        if (track is null) return false;

        track.Genres.Clear();
        tracks.Remove(track);
        await uow.SaveChangesAsync();
        return true;
    }
}

public class GenreAdminService(IGenreRepository genres, IUnitOfWork uow, IMapper mapper) : IGenreAdminService
{
    public async Task<List<GenreDto>> GetAllAsync()
        => mapper.Map<List<GenreDto>>(await genres.GetAllAsync());

    public async Task<GenreDto?> GetByIdAsync(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        return genre is null ? null : mapper.Map<GenreDto>(genre);
    }

    public async Task<GenreDto> CreateAsync(GenreInputDto dto)
    {
        var genre = new Genre { GenreMusic = dto.GenreMusic, Slug = dto.Slug, Color = dto.Color };
        await genres.AddAsync(genre);
        await uow.SaveChangesAsync();
        return mapper.Map<GenreDto>(genre);
    }

    public async Task<bool> UpdateAsync(int id, GenreInputDto dto)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null) return false;

        genre.GenreMusic = dto.GenreMusic;
        genre.Slug = dto.Slug;
        genre.Color = dto.Color;
        await uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        if (genre is null) return false;

        genres.Remove(genre);
        await uow.SaveChangesAsync();
        return true;
    }
}
