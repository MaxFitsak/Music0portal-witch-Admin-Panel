using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaksymMusic.Controllers;

public class HomeController(IHomeService homeService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        int? genreId,
        string? artist,
        string? search,
        string sortOrder = "date_desc",
        int page = 1)
    {
        bool isAuthenticated = User.Identity?.IsAuthenticated == true;

        var filter = new HomeFilterDto
        {
            GenreId = genreId,
            Artist = artist,
            Search = search,
            SortOrder = sortOrder,
            Page = page,
            UserEmail = isAuthenticated ? User.FindFirstValue(ClaimTypes.Email) : null,
            UserName = isAuthenticated ? User.Identity?.Name : null
        };

        var result = await homeService.GetHomePageDataAsync(filter);

        return View(result);
    }
}
