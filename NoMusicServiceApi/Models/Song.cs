using System.ComponentModel.DataAnnotations;

namespace NoMusicAppApi.Models;

public class Song
{
    [Key]
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Artist { get; set; }
    public string? Album { get; set; }
    public int Duration { get; set; } // Duration in seconds
    public string? Genre { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Lyrics { get; set; }
}
