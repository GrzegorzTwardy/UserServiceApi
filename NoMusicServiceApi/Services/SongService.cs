using Microsoft.EntityFrameworkCore;
using NoMusicAppApi.Data;
using NoMusicAppApi.Models;
using System.Net.WebSockets;

namespace NoMusicAppApi.Services;

public interface ISongService
{
    Task<IEnumerable<Song>> GetAllSongsAsync(); // GET
    Task<Song?> GetSongByIdAsync(int id); // GET by ID
    Task AddSongAsync(Song song); // POST
    Task<bool> UpdateSongAsync(int id, Song song); // PUT
    Task<bool> DeleteSongAsync(int id); // DELETE
}

public class SongService : ISongService
{
    private readonly DataContext _context;

    public SongService(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Song>> GetAllSongsAsync()
    {
        return await _context.Songs.ToListAsync();
    }

    public async Task<Song?> GetSongByIdAsync(int id)
    {
        return await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);
    }
    
    public async Task AddSongAsync(Song song)
    {
        if (song == null)
        {
            throw new ArgumentNullException(nameof(song), "Song cannot be null.");
        }
        await _context.Songs.AddAsync(song);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateSongAsync(int id, Song song)
    {
        if (song == null)
        {
            return false;
        }

        var existingSong = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);

        if (existingSong == null)
        {
            return false;
        }
        _context.Entry(existingSong).CurrentValues.SetValues(song);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteSongAsync(int id)
    {
        var existingSong = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);

        if (existingSong != null)
        {
            _context.Remove(existingSong);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}
