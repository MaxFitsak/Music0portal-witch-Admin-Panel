using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaksymMusic.Controllers;

public class AuthController(IAuthService authService) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(AuthDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        if (!await authService.RegisterAsync(dto))
        {
            ModelState.AddModelError("Email", "Користувач із такою електронною поштою вже зареєстрований.");
            return View(dto);
        }

        await SignInUserAsync(dto.FirstName, dto.Email);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var user = await authService.LoginAsync(dto);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Невірний логін або пароль");
            return View(dto);
        }

        await SignInUserAsync(user.FirstName, user.Email);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> RequestMusican()
    {
        await authService.RequestMusicianAsync(
            User.FindFirstValue(ClaimTypes.Email),
            User.Identity?.Name);

        return View();
    }

    private async Task SignInUserAsync(string name, string email)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, name),
            new(ClaimTypes.Email, email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
