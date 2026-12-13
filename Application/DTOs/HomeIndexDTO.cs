namespace Application.DTOs;

public class HomeFilterDto
{
    public int? GenreId { get; set; }
    public string? Artist { get; set; }
    public string? Search { get; set; }
    public string SortOrder { get; set; } = "date_desc";
    public int Page { get; set; } = 1;
    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
}

public class HomeIndexResultDto
{
    public bool IsMusician { get; set; }
    public bool IsPendingApproval { get; set; }
    public List<GenreDto> Genres { get; set; } = new();
    public List<string> Artists { get; set; } = new();
    public List<TrackDto> Tracks { get; set; } = new();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalTracks { get; set; }

    // Эхо выбранных фильтров, чтобы представлению не нужен был ViewBag.
    public int? SelectedGenreId { get; set; }
    public string? SelectedArtist { get; set; }
    public string? SearchQuery { get; set; }
    public string SortOrder { get; set; } = "date_desc";
}
