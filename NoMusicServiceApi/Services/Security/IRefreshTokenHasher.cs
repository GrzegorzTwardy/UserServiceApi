namespace NoMusicAppApi.Services.Security;

public interface IRefreshTokenHasher
{
    string HashToken(string token);
}
