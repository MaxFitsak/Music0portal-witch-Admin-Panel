using System.Security.Claims;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaksymMusic.Controllers;

public class MusicController(IMusicService musicService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Upload()
    {
        ViewBag.Genres = await musicService.GetGenresWithDefaultSeedAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(string title, string artist, int? genreId, IFormFile? audioFile, IFormFile? coverFile)
    {
        bool isAuthenticated = User.Identity?.IsAuthenticated == true;

        using var audioStream = audioFile?.Length > 0 ? audioFile.OpenReadStream() : null;
        using var coverStream = coverFile?.Length > 0 ? coverFile.OpenReadStream() : null;

        var dto = new TrackUploadDto
        {
            Title = title,
            Artist = artist,
            GenreId = genreId,
            AudioStream = audioStream,
            AudioFileName = audioFile?.FileName,
            CoverStream = coverStream,
            CoverFileName = coverFile?.FileName,
            UserEmail = isAuthenticated ? User.FindFirstValue(ClaimTypes.Email) : null,
            UserName = isAuthenticated ? User.Identity?.Name : null
        };

        var result = await musicService.UploadTrackAsync(dto);

        if (!result.Success)
        {
            ViewBag.Genres = await musicService.GetGenresWithDefaultSeedAsync();
            ViewBag.ErrorMessage = result.ErrorMessage;
            return View();
        }

        return RedirectToAction("Index", "Home");
    }
}
