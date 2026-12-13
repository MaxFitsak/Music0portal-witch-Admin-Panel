using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AdminPanel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserAdminService users) : ControllerBase
{
    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<List<UserAdminDto>>> GetUsers()
        => Ok(await users.GetAllAsync());

    // GET: api/User/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserAdminDto>> GetUser(int id)
    {
        var user = await users.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    // DELETE: api/User/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
        => await users.DeleteAsync(id) ? NoContent() : NotFound();

    // POST: api/User/5/approve-musician
    [HttpPost("{id}/approve-musician")]
    public async Task<IActionResult> ApproveMusician(int id)
        => await users.ApproveMusicianAsync(id)
            ? Ok(new { message = "Заявку успішно схвалено. Користувач отримав статус музиканта!" })
            : NotFound();

    // POST: api/User/5/reject-musician
    [HttpPost("{id}/reject-musician")]
    public async Task<IActionResult> RejectMusician(int id)
        => await users.RejectMusicianAsync(id)
            ? Ok(new { message = "Заявку відхилено." })
            : NotFound();
}
