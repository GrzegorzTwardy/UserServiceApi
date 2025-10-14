using Azure.Core;
using Microsoft.AspNetCore.Identity;
using NoMusicAppApi.Data;
using NoMusicAppApi.enums;
using NoMusicAppApi.Models;
using NoMusicAppApi.Services.Security;

namespace NoMusicAppApi.seeders;

public interface INoMusicAppSeeder
{
    void SeedData();
}

public class NoMusicAppSeeder : INoMusicAppSeeder
{
    private readonly DataContext _context;

    public NoMusicAppSeeder(DataContext context)
    {
        _context = context;
    }

    // Main method to seed data into all necessary tables
    public void SeedData()
    {
        if (!_context.Songs.Any())
        {
            SeedSongs();
            SeedUsers();
        }
    }

    // Method to seed particular data, e.g., songs
    private void SeedSongs()
    {
        var songs = new List<Song>
        {
            new()
            {
                Title = "Song 1", Artist = "No", Album = " - ", Duration = 150, 
                Genre = "House", CoverImageUrl = "https://abc.com/1.png", Lyrics = ""
            },
            new() 
            {
                Title = "Song 2", Artist = "No", Album = " - ", Duration = 162, 
                Genre = "Tech House", CoverImageUrl = "https://abc.com/2.png", Lyrics = ""
            },
            new()
            {
                Title = "Song 3", Artist = "Tyler", Album = "Album 2", Duration = 181, 
                Genre = "Rap", CoverImageUrl = "https://abc.com/3.png", Lyrics = "abc"
            }
        };

        _context.Songs.AddRange(songs);
        _context.SaveChanges();
    }

    private void SeedUsers()
    {
        var users = new List<User>
        {
            CreateUser(username: "No", email: "no@gmail.com", plainPassword: "password123", role: UserRole.Admin),
            CreateUser(username: "marian", email: "marian@gmail.com", plainPassword: "223"),
            CreateUser(username: "wiesiek2", email: "ww2@gmail.com", plainPassword: "urye73", role: UserRole.Admin)
        };

        _context.Users.AddRange(users);
        _context.SaveChanges();
    }

    private static User CreateUser(string username, string email, string plainPassword, UserRole role = UserRole.Customer)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            Role = role
        };
        user.PasswordHash = new PasswordHasher().HashPassword(plainPassword);
        return user;
    }
}
