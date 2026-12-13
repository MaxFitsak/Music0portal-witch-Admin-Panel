using Application.DTOs;

namespace Application.Interfaces;

public interface IMusicService
{
    Task<List<GenreDto>> GetGenresWithDefaultSeedAsync();
    Task<(bool Success, string? ErrorMessage)> UploadTrackAsync(TrackUploadDto dto);
}
