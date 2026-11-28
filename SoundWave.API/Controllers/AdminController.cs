using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.AdminServices;
using SoundWave.Business.Services.SongServices;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Authorization;

namespace SoundWave.API.Controllers;

// Sadece "Admin" rolü olan token'lar girebilir. Diğerleri 403 alır.
[ApiController]
[Route("api/admin")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController(IAdminService adminService, ISongService songService) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> Stats() => Ok(await adminService.GetStatsAsync());

    // ---------- Şarkılar ----------

    // Liste: kullanıcı tarafındaki sayfalı arama aynen kullanılır
    [HttpGet("songs")]
    public async Task<IActionResult> Songs([FromQuery] SongQueryDto query) =>
        Ok(await songService.GetPagedAsync(query));

    [HttpGet("songs/{id:int}")]
    public async Task<IActionResult> GetSong(int id)
    {
        var song = await adminService.GetSongAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    [HttpPost("songs")]
    public async Task<IActionResult> CreateSong(SongSaveDto dto)
    {
        if (!await adminService.AlbumExistsAsync(dto.AlbumId))
            return AlbumNotFound();

        var id = await adminService.CreateSongAsync(dto);
        return CreatedAtAction(nameof(GetSong), new { id }, new { id });
    }

    [HttpPut("songs/{id:int}")]
    public async Task<IActionResult> UpdateSong(int id, SongSaveDto dto)
    {
        if (!await adminService.AlbumExistsAsync(dto.AlbumId))
            return AlbumNotFound();

        return await adminService.UpdateSongAsync(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("songs/{id:int}")]
    public async Task<IActionResult> DeleteSong(int id) =>
        await adminService.DeleteSongAsync(id) ? NoContent() : NotFound();

    [HttpGet("albums")]
    public async Task<IActionResult> Albums() => Ok(await adminService.GetAlbumsAsync());

    // ---------- Kullanıcılar ----------

    [HttpGet("users")]
    public async Task<IActionResult> Users() => Ok(await adminService.GetUsersAsync());

    [HttpPut("users/{id:int}/package")]
    public async Task<IActionResult> ChangePackage(int id, ChangePackageDto dto) =>
        await adminService.ChangePackageAsync(id, dto) ? NoContent() : NotFound();

    private IActionResult AlbumNotFound()
    {
        ModelState.AddModelError(nameof(SongSaveDto.AlbumId), "Seçilen albüm bulunamadı.");
        return ValidationProblem(ModelState);
    }
}
