using Microsoft.IdentityModel.Tokens;
using NoMusicAppApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace NoMusicAppApi.Services;

public interface IJwtGenerationService
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
}

public class JwtGenerationService(IConfiguration config) : IJwtGenerationService
{
    public string GenerateToken(User user)
    {
        // "claim" is a key-value pair that contains information about the user
        var claims = new List<Claim>
        {
            new Claim("userId", user.Id.ToString()),
            new Claim("username", user.Username),
            new Claim("email", user.Email),
            new Claim("role", user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetValue<string>("Jwt:SecretKey")!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: config.GetValue<string>("Jwt:Issuer"),
            audience: config.GetValue<string>("Jwt:Audience"),
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }

    public string GenerateRefreshToken()
    {
        var randomNum = new byte[32]; // Tworzy tablicę 32 bajtów
        using var rng = RandomNumberGenerator.Create(); // Tworzy kryptograficznie bezpieczny generator liczb losowych
        rng.GetBytes(randomNum); // Wypełnia tablicę losowymi bajtami
        return Convert.ToBase64String(randomNum); // Konwertuje bajty na ciąg Base64 i zwraca go
    }
}
