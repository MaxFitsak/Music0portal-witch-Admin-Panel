using Application.DTOs;

namespace Application.Interfaces;

public interface IUserAdminService
{
    Task<List<UserAdminDto>> GetAllAsync();
    Task<UserAdminDto?> GetByIdAsync(int id);
    Task<bool> DeleteAsync(int id);
    Task<bool> ApproveMusicianAsync(int id);
    Task<bool> RejectMusicianAsync(int id);
}

public interface ITrackAdminService
{
    Task<List<TrackDto>> GetAllAsync();
    Task<TrackDto?> GetByIdAsync(int id);
    Task<bool> DeleteAsync(int id);
}

public interface IGenreAdminService
{
    Task<List<GenreDto>> GetAllAsync();
    Task<GenreDto?> GetByIdAsync(int id);
    Task<GenreDto> CreateAsync(GenreInputDto dto);
    Task<bool> UpdateAsync(int id, GenreInputDto dto);
    Task<bool> DeleteAsync(int id);
}
