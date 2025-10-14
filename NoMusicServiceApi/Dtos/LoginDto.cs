using System.ComponentModel.DataAnnotations;

namespace NoMusicAppApi.Dtos;

public class LoginDto
{
    //[Required(ErrorMessage = "Username is required.")]
    //[MinLength(1)]
    public string? Username { get; set; } = string.Empty;

    //[Required(ErrorMessage = "Password is required.")]
    //[MinLength(1)]
    public string? Password { get; set; } = string.Empty; // plain text password
}
