using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Cryptography;

namespace NoMusicAppApi.Services.Security;

public class PasswordHasher : IPasswordHasher
{
    private const int _saltSize = 16; // 16 bytes = 128 bits
    private const int _hashSize = 32; // 32 bytes = 256 bits
    private const int _iterations = 100000;

    public string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(_saltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, HashAlgorithmName.SHA256, _hashSize);

        return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}"; // hash and salt in one
    }

    public bool Verify(string input, string hashAndSalt)
    {
        string[] parts = hashAndSalt.Split('-');
        byte[] correctHash = Convert.FromHexString(parts[0]); // zamiana na bajty, funkcja porownojaca korzysta z bajtow
        byte[] salt = Convert.FromHexString(parts[1]); // mozna teraz wykorzystac sol w odpowiedniej formie do zahashowania input

        byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(input, salt, _iterations, HashAlgorithmName.SHA256, _hashSize);

        return CryptographicOperations.FixedTimeEquals(correctHash, inputHash); // fixedtimeequals sprawdza okreslony czas, co zapobiega jakims atakom
    }
}