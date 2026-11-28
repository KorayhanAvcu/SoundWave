using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.SongServices;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Extensions;

namespace SoundWave.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SongsController(ISongService songService) : ControllerBase
{
    // GET api/songs?search=komiku&level=Premium&page=1&pageSize=10
    // Kilitli şarkılar da listelenir (UI "Kilidi aç" gösterir); dinleme kontrolü GetById'da.
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SongQueryDto query)
    {
        var result = await songService.GetPagedAsync(query);
        return Ok(result);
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

        // 3. Yetiyorsa şarkıyı ver (dinlenme sayısı burada değil, çalmaya başlayınca artar)
        return Ok(song);
    }

    // POST api/songs/5/play → oynatıcı çalmaya başlayınca Fetch API ile çağrılır.
    // Sayfayı açıp çalmadan çıkan kullanıcı dinlenme sayısını artırmaz.
    [HttpPost("{id:int}/play")]
    public async Task<IActionResult> Play(int id)
    {
        var song = await songService.GetByIdAsync(id);
        if (song is null)
            return NotFound();

        // Aynı kural burada da geçerli: paketi yetmeyen sayacı artıramaz
        if (!User.CanListen(song.RequiredLevel))
            return Forbid();

        await songService.IncrementPlayCountAsync(id);
        return NoContent();
    }
}