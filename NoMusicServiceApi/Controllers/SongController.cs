using NoMusicAppApi.Data;
using NoMusicAppApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using NoMusicAppApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace NoMusicAppApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SongController : ControllerBase
{
    private readonly ISongService _songService;

    public SongController(ISongService service)
    {
        _songService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetSongs()
    {
        var songs = await _songService.GetAllSongsAsync();
        return Ok(songs);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Song>> GetSongById(int id)
    {
        var song = await _songService.GetSongByIdAsync(id);
        if (song == null)
        {
            return NotFound($"Song with ID {id} not found.");
        }
        return Ok(song);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> AddSong(Song song)
    {
        if (song == null)
        {
            return BadRequest("Song cannot be null.");
        }
        await _songService.AddSongAsync(song);
        return CreatedAtAction(nameof(GetSongById), new { id = song.Id }, song);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSong(int id, [FromBody] Song song) // [FromBody] tells framework that the song is obtained from the request body
    {
        if (song == null)
        {
            return BadRequest("Song cannot be null.");
        }

        if (id <= 0 || song.Id != id)
        {
            return BadRequest("ID mismatch between route and song body.");
        }

        var updated = await _songService.UpdateSongAsync(id, song);
        if (!updated)
        {
            return NotFound($"Song with ID {id} not found.");
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSong(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid song ID.");
        }
        var deleted = await _songService.DeleteSongAsync(id);
        if (!deleted)
        {
            return NotFound($"Song with ID {id} not found.");
        }
        return NoContent(); // 204 No Content
    }
}

// To jest starsza wersja kontrolera, w której logika biznesowa (głównie opracje na bazie danych)
// były wykonywane bezpośrednio. Zamiast tego korzystamy z serwisu `ISongService`, który wykonuje te operacje.
//
//[ApiController]
//[Route("[controller]")]
//public class SongController : ControllerBase
//{
//    private readonly DataContext _context;

//    public SongController(DataContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public IActionResult GetSongs()
//    {
//        var songs = _context.Songs.ToList();
//        if (songs == null || !songs.Any())
//        {
//            return NotFound("No songs found.");
//        }
//        return Ok(songs);
//    }
//}

