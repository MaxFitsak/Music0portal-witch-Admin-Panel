using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Application.DTOs;

public class AuthDTO
{
    public int id { get; set; }

    [Required(ErrorMessage = "Фіміля обовязкова")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Прізвище має бути ві 2 до 59 символів")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Нікнейм обовязковий")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Нікнейи має бути ві 2 до 59 символів")]
    public string Nickname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обов'язковий")]
    [MinLength(6, ErrorMessage = "Пароль повинен бути від 6 символів")]
    public string Password { get; set; } = string.Empty;

    [Compare("Password", ErrorMessage = "Паролі не співпадають")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "email обов'язковий")]
    [EmailAddress(ErrorMessage = "Не коректний email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Номер телефону обозязковий")]
    public int Phone { get; set; }
}

public class LoginDTO
{
    [Required(ErrorMessage = "Введіть електронну пошту")]
    [EmailAddress(ErrorMessage = "Некоректний формат пошти")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Результат успешного входа: то, что нужно веб-слою, без сущности и хеша пароля.</summary>
public class AuthenticatedUserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
