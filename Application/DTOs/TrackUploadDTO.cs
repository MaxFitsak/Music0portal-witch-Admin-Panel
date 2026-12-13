namespace Application.DTOs;

public class TrackUploadDto
{
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int? GenreId { get; set; }

    public Stream? AudioStream { get; set; }
    public string? AudioFileName { get; set; }

    public Stream? CoverStream { get; set; }
    public string? CoverFileName { get; set; }

    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
}
