using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Application.DTOs;

public class UserAdminDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsPendingMusician { get; set; }
}

public class GenreInputDto
{
    [Required] public string GenreMusic { get; set; } = string.Empty;
    [Required] public string Slug { get; set; } = string.Empty;
    public string Color { get; set; } = "#7c3aed";
}
