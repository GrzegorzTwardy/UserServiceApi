using System.ComponentModel.DataAnnotations;

namespace NoMusicAppApi.Dtos;

public class RegisterDto
{
    //[Required(ErrorMessage = "Username is required.")]
    //[MinLength(1)]
    public string? Username { get; set; } = string.Empty;

    //[Required(ErrorMessage = "Password is required.")]
    //[MinLength(1)]
    public string? Password { get; set; } = string.Empty;

    //[RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$",
    // ErrorMessage = "Invalid address.")]
    public string? Email { get; set; } = string.Empty;
}
