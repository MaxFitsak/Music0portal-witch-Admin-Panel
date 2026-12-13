using Application.Abstractions;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class MusicService(
    IGenreRepository genres,
    ITrackRepository tracks,
    IUserRepository users,
    IUnitOfWork uow,
    IFileStorage storage,
    IMapper mapper) : IMusicService
{
    public async Task<List<GenreDto>> GetGenresWithDefaultSeedAsync()
    {
        var existing = await genres.GetAllAsync();

        if (existing.Count == 0)
        {
            await genres.AddRangeAsync(new[]
            {
                new Genre { GenreMusic = "Pop", Slug = "pop", Color = "#ec4899" },
                new Genre { GenreMusic = "Hip-Hop", Slug = "hip-hop", Color = "#8b5cf6" },
                new Genre { GenreMusic = "Rock", Slug = "rock", Color = "#ef4444" },
                new Genre { GenreMusic = "Synthwave", Slug = "synthwave", Color = "#06b6d4" },
                new Genre { GenreMusic = "Electronic", Slug = "electronic", Color = "#10b981" }
            });
            await uow.SaveChangesAsync();
            existing = await genres.GetAllAsync();
        }

        return mapper.Map<List<GenreDto>>(existing);
    }

    public async Task<(bool Success, string? ErrorMessage)> UploadTrackAsync(TrackUploadDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Artist))
            return (false, "Заповніть назву треку та ім'я виконавця.");

        if (dto.AudioStream == null || string.IsNullOrEmpty(dto.AudioFileName))
            return (false, "Будь ласка, оберіть аудіофайл (.mp3, .wav, .ogg).");

        string audioUrl = await storage.SaveAsync(dto.AudioStream, dto.AudioFileName, "tracks");

        string? coverUrl = null;
        if (dto.CoverStream != null && !string.IsNullOrEmpty(dto.CoverFileName))
            coverUrl = await storage.SaveAsync(dto.CoverStream, dto.CoverFileName, "covers");

        var owner = await users.FindByIdentityAsync(dto.UserEmail, dto.UserName);

        var track = new Track
        {
            Title = dto.Title.Trim(),
            Artist = dto.Artist.Trim(),
            AudioUrl = audioUrl,
            CoverUrl = coverUrl,
            UserId = owner?.Id,
            CreatedAt = DateTime.UtcNow
        };

        if (dto.GenreId.HasValue)
        {
            var genre = await genres.GetByIdAsync(dto.GenreId.Value);
            if (genre != null)
                track.Genres.Add(genre);
        }

        await tracks.AddAsync(track);
        await uow.SaveChangesAsync();

        return (true, null);
    }
}
