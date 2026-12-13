using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenreController(IGenreAdminService genres) : ControllerBase
{
    // GET: api/Genre
    [HttpGet]
    public async Task<ActionResult<List<GenreDto>>> GetGenres()
        => Ok(await genres.GetAllAsync());

    // GET: api/Genre/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GenreDto>> GetGenre(int id)
    {
        var genre = await genres.GetByIdAsync(id);
        return genre is null ? NotFound() : Ok(genre);
    }

    // POST: api/Genre
    [HttpPost]
    public async Task<ActionResult<GenreDto>> PostGenre(GenreInputDto dto)
    {
        var created = await genres.CreateAsync(dto);
        return CreatedAtAction(nameof(GetGenre), new { id = created.Id }, created);
    }

    // PUT: api/Genre/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGenre(int id, GenreInputDto dto)
        => await genres.UpdateAsync(id, dto) ? NoContent() : NotFound();

    // DELETE: api/Genre/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenre(int id)
        => await genres.DeleteAsync(id) ? NoContent() : NotFound();
}
