namespace Domain.Entities;

public class Track
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Artist { get; set; }
    
    public string AudioUrl { get; set; } = string.Empty;
    
    public string? CoverUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public int? UserId { get; set; }
    public User? User { get; set; }
    
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();
}