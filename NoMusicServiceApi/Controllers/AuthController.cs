using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoMusicAppApi.Dtos;
using NoMusicAppApi.Models;
using NoMusicAppApi.Services;

namespace NoMusicAppApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IHostEnvironment _env;

    public AuthController(IAuthService authService, IUserService userService, IHostEnvironment env)
    {
        _authService = authService;
        _userService = userService;
        _env = env;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<User>>> Register(RegisterDto credentials)
    {
        var result = await _authService.RegisterAsync(credentials);

        if (!result.IsSuccess)
        {
            return BadRequest(ApiResponse<User>.Failure("Registration error: " + result.ErrorMessage));
        }
        // 201
        return Created(
            $"/users/{result.Data!.Id}",
            ApiResponse<User>.Success(result.Data, $"New user '{result.Data.Username}' has been created.")
        );
    }


    [HttpPost("login")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<ApiResponse<TokenResponseDto>>> Login(LoginDto credentials)
    {
        if (credentials.Username == null || credentials.Password == null)
        {
            return BadRequest(ApiResponse<TokenResponseDto>.Failure("Login error: All fields are required."));
        }

        var result = await _authService.LoginAsync(credentials); // ServiceResult obj (TokenResponseDto = JWT + refr token)

        if (!result.IsSuccess)
        {
            return BadRequest(ApiResponse<TokenResponseDto>.Failure("Login error: Invalid username or password."));
        }

        // Dodawanie refresh tokena do cookie
        Response.Cookies.Append("refreshToken", result.Data!.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            //Secure = !_env.IsDevelopment(), // for dev
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        return Ok(ApiResponse<TokenResponseDto>.Success(result.Data, "Login successful."));
    }


    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<TokenResponseDto>>> Refresh()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest(ApiResponse<TokenResponseDto>.Failure("Couldn't refresh tokens: missing refresh token.")); // No token in cookie
        }

        var result = await _authService.RefreshTokens(refreshToken);

        if (result.Data == null || result.Data.AccessToken == null || result.Data.RefreshToken == null)
        {
            //return Unauthorized("Invalid refresh token.");
            return Unauthorized(ApiResponse<TokenResponseDto>.Failure("Couldn't refresh tokens: " + result.ErrorMessage));
        }

        // Nadpisanie refresh tokena do cookie
        Response.Cookies.Append("refreshToken", result.Data.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            //Secure = !_env.IsDevelopment(), // for dev
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        return Ok(ApiResponse<TokenResponseDto>.Success(result.Data, "Tokens refreshed."));
    }


    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            await _authService.LogoutAsync(refreshToken);// remove refresh token from database
        }

        // delete cookie with refresh token
        Response.Cookies.Delete("refreshToken");

        // do not return logged out user
        return Ok(new ApiResponse<object>(true, "Logout successful.", null));
    }


    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public ActionResult<ApiResponse<object>> TestAuthAdmin()
    {
        return Ok(new ApiResponse<object>(true, "You are authenticated (admin).", null));
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<IEnumerable<User>>>> GetUsersAsync()
    {
        var users = await _userService.GetAllUsers();
        return Ok(ApiResponse<IEnumerable<User>>.Success(users, "Users"));
    }


    // Niby mniej bezpieczny logout
    //[HttpPost("logout")]
    //public async Task<IActionResult> Logout()
    //{
    //    var refreshToken = Request.Cookies["refreshToken"];
    //    var logoutMessage = "";

    //    if (string.IsNullOrEmpty(refreshToken))
    //    {
    //        logoutMessage = "There was no refresh token in the cookie.";
    //    }
    //    else
    //    {
    //        var user = await _authService.LogoutAsync(refreshToken);// remove refresh token from database  
    //        if (user == null)
    //        {
    //            logoutMessage = $"Refresh token not found in the database.";
    //        }
    //    }

    //    // forcefully expire cookie with refresh token
    //    Response.Cookies.Append("refreshToken", "", new CookieOptions
    //    {
    //        HttpOnly = true,
    //        //Secure = !_env.IsDevelopment(), // for dev
    //        Secure = true,
    //        SameSite = SameSiteMode.Lax,
    //        Expires = DateTime.Now.AddDays(-1)
    //    });

    //    // do not return logged out user
    //    return Ok(new ApiResponse<object>(true, logoutMessage + " Logout successful.", null));
    //}
}
