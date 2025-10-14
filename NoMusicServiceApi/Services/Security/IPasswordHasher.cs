namespace NoMusicAppApi.Services.Security;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool Verify(string input, string hashAndSalt);
}
