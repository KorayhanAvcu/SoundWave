using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.SongServices;
using SoundWave.Shared.Extensions;

namespace SoundWave.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SongsController(ISongService songService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var songs = await songService.GetAllAsync();
        return Ok(songs);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        // 1. Şarkıyı getir
        var song = await songService.GetByIdAsync(id);
        if (song is null)
            return NotFound();

        // 2. Paketi yetiyor mu?
        if (!User.CanListen(song.RequiredLevel))
            return Forbid();

        // 3. Yetiyorsa dinlenme sayısını artır ve şarkıyı ver
        await songService.IncrementPlayCountAsync(id);
        return Ok(song);
    }
}