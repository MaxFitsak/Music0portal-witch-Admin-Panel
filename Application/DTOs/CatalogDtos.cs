namespace Application.DTOs;

public class GenreDto
{
    public int Id { get; set; }
    public string GenreMusic { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

public class TrackDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string AudioUrl { get; set; } = string.Empty;
    public string? CoverUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UserId { get; set; }
    public List<GenreDto> Genres { get; set; } = new();
}
