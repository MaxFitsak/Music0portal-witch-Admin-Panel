namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string Nickname { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    
    public UserRole Role { get; set; } = UserRole.Listener;
    
    public bool IsPendingMusician { get; set; } = false;
    
    public ICollection<Track> Musics { get; set; } = new List<Track>();
}