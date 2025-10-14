using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NoMusicAppApi.Data;
using NoMusicAppApi.Dtos;
using NoMusicAppApi.Models;
using NoMusicAppApi.Services.Security;
using System.Net.WebSockets;
using System.Reflection;
using System.Text.RegularExpressions;

namespace NoMusicAppApi.Services;

//Wygaśnięcie: Gdy access token wygasa, klient (np.przeglądarka lub aplikacja mobilna) wysyła refresh token do specjalnego endpointa /refresh.
// Po zalogowaniu i otrzymaniu refresh token, użytkownik będzie podawać w requestach sam Access Token do momentu jego wygaśnięcia.
// Po wygaśnięciu klient wysyła request z Refresh Token do specjalnego endpointa /refresh-token, aby otrzymać nowe tokeny

public interface IAuthService
{
    Task<ServiceResult<TokenResponseDto>> RefreshTokens(string refreshToken);
    Task<ServiceResult<User>> RegisterAsync(RegisterDto request); // Explanation of (User?, string?) => if validation failed = (null, msg), otherwise = (user, null)
    Task<ServiceResult<TokenResponseDto>> LoginAsync(LoginDto request); // returns JWT token or null if login failed
    Task<User?> LogoutAsync(string refreshToken); // doesnt return ServiceResult, because logout always ends successfully
}

public class AuthService : IAuthService
{
    private readonly DataContext _context;
    private readonly IJwtGenerationService _jwtGenerationService;

    public AuthService(DataContext context, IJwtGenerationService jwtGenerationService)
    {
        _context = context;
        _jwtGenerationService = jwtGenerationService;
    }

    // metoda pomocnicza, która zwraca TokenReponseDto - generuje nowe tokeny podanego dla użytkownika
    private async Task<TokenResponseDto> CreateTokenResponse(User user)
    {
        var response = new TokenResponseDto
        {
            AccessToken = _jwtGenerationService.GenerateToken(user),// Generate JWT token here
            RefreshToken = await CreateAndSaveRefreshToken(user)
        };
        return response;
    }

    private async Task<string> CreateAndSaveRefreshToken(User user)
    {
        var refreshToken = _jwtGenerationService.GenerateRefreshToken();
        var hashedToken = new RefreshTokenHasher().HashToken(refreshToken);
        user.RefreshToken = hashedToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();
        return refreshToken; // zwracamy dla cookie niezahashowany refr token
    }

    private async Task<User?> ValidateUserRefreshToken(string refreshToken)
    {
        var hashedToken = new RefreshTokenHasher().HashToken(refreshToken);
        var user = await _context.Users.FirstOrDefaultAsync(u =>
            hashedToken == u.RefreshToken &&
            u.RefreshTokenExpiryTime > DateTime.UtcNow);

        return user;
    }

    //odniawia tokeny po walidacji refresh token
    public async Task<ServiceResult<TokenResponseDto>> RefreshTokens(string refreshToken)
    {
        var user = await ValidateUserRefreshToken(refreshToken);

        if (user is null)
            return ServiceResult<TokenResponseDto>.Failure("Invalid refresh token.");

        var tokens = await CreateTokenResponse(user);
        return ServiceResult<TokenResponseDto>.Success(tokens);
    }

    // register customer async
    public async Task<ServiceResult<User>> RegisterAsync(RegisterDto request)
    {
        // validation of credentials
        if (string.IsNullOrWhiteSpace(request.Username))
            return ServiceResult<User>.Failure("Username is required.");

        if (request.Username.Length < 1)
            return ServiceResult<User>.Failure("Username is too short.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return ServiceResult<User>.Failure("Password is required");

        // TODO: add more rules
        if (request.Password.Length < 6)
            return ServiceResult<User>.Failure("Password must be at least 6 characters long.");

        try
        {
            var mail = new System.Net.Mail.MailAddress(request.Email);
            if (mail.Address != request.Email)
                return ServiceResult<User>.Failure("Invalid email address.");
        }
        catch
        {
            return ServiceResult<User>.Failure("Invalid email address.");
        }

        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return ServiceResult<User>.Failure($"Username {request.Username} already exists.");
        }

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return ServiceResult<User>.Failure($"The address '{request.Email}' has already been used.");
        }

        // creating new user
        var user = new User();

        var hashedPassword = new PasswordHasher().HashPassword(request.Password);

        user.Username = request.Username;
        user.PasswordHash = hashedPassword;
        user.Email = request.Email;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return ServiceResult<User>.Success(user);
    }

    public async Task<ServiceResult<TokenResponseDto>> LoginAsync(LoginDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return ServiceResult<TokenResponseDto>.Failure("Login error.");
        }
        else if (!new PasswordHasher().Verify(request.Password!, user.PasswordHash!))
        {
            return ServiceResult<TokenResponseDto>.Failure("Login error.");
        }

        TokenResponseDto response = await CreateTokenResponse(user);

        return ServiceResult<TokenResponseDto>.Success(response); ;
    }

    public async Task<User?> LogoutAsync(string refreshToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _context.SaveChangesAsync();
            //return;
        }

        return user;
    }
}
