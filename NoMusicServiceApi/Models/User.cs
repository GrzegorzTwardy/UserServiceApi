using NoMusicAppApi.enums;

namespace NoMusicAppApi.Models;

public class User
{
    public Guid Id { get; set; }
    public string? Username { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    // poniżej są chwilowe właściwości dla refresh token, ale to sprawia, ze uzytkownik moze miec max 1 refr token,
    // czyli nie bedzie mozna sie np. logowac na wielu uzadzeniach na raz.
    public string? RefreshToken { get; set; } = string.Empty;
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
