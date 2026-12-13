using Application.Abstractions;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class HomeService(
    IUserRepository users,
    ITrackRepository tracks,
    IGenreRepository genres,
    IMapper mapper) : IHomeService
{
    private const int PageSize = 5;

    public async Task<HomeIndexResultDto> GetHomePageDataAsync(HomeFilterDto filter)
    {
        bool isMusician = false;
        bool isPendingApproval = false;

        if (!string.IsNullOrEmpty(filter.UserEmail) || !string.IsNullOrEmpty(filter.UserName))
        {
            var user = await users.FindByIdentityAsync(filter.UserEmail, filter.UserName);
            if (user != null)
            {
                isMusician = user.Role is UserRole.Musician or UserRole.Admin;
                isPendingApproval = user.IsPendingMusician;
            }
        }

        int page = filter.Page < 1 ? 1 : filter.Page;
        var query = new TrackQuery(filter.GenreId, filter.Artist, filter.Search, filter.SortOrder, page, PageSize);

        var (items, total) = await tracks.SearchAsync(query);
        int totalPages = (int)Math.Ceiling(total / (double)PageSize);

        // Запрошена страница за пределами диапазона: возвращаем последнюю.
        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
            (items, total) = await tracks.SearchAsync(query with { Page = page });
        }

        return new HomeIndexResultDto
        {
            IsMusician = isMusician,
            IsPendingApproval = isPendingApproval,
            Genres = mapper.Map<List<GenreDto>>(await genres.GetAllAsync()),
            Artists = (await tracks.GetArtistsAsync()).ToList(),
            Tracks = mapper.Map<List<TrackDto>>(items),
            CurrentPage = page,
            TotalPages = totalPages,
            TotalTracks = total,
            SelectedGenreId = filter.GenreId,
            SelectedArtist = filter.Artist,
            SearchQuery = filter.Search,
            SortOrder = filter.SortOrder
        };
    }
}
