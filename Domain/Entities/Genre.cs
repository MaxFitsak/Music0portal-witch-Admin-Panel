namespace Domain.Entities;

public class Genre
{
    public int Id { get; set; }
    public required string GenreMusic { get; set; }
    public required string Slug { get; set; }
    public string Color { get; set; } = "#7c3aed";
    
    public ICollection<Track> Tracks { get; set; } = new List<Track>();
}