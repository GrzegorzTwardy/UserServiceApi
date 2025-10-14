using System.Security.Cryptography;

namespace NoMusicAppApi.Services.Security;

public class RefreshTokenHasher : IRefreshTokenHasher
{
    public string HashToken(string token)
    {
        byte[] hash = SHA256.HashData(Convert.FromBase64String(token));

        return Convert.ToBase64String(hash);
    }
}
