using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrackController(ITrackAdminService tracks) : ControllerBase
{
    // GET: api/Track
    [HttpGet]
    public async Task<ActionResult<List<TrackDto>>> GetTracks()
        => Ok(await tracks.GetAllAsync());

    // GET: api/Track/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TrackDto>> GetTrack(int id)
    {
        var track = await tracks.GetByIdAsync(id);
        return track is null ? NotFound() : Ok(track);
    }

    // DELETE: api/Track/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrack(int id)
        => await tracks.DeleteAsync(id) ? NoContent() : NotFound();
}
