using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens; // to nwm
using Microsoft.OpenApi.Models;
using NoMusicAppApi.Data;
using NoMusicAppApi.seeders;
using NoMusicAppApi.Services;
using NoMusicAppApi.Services.Security;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;


namespace NoMusicAppApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // converting enums to strings
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddOpenApi();
        
             // Adding CORS to allow Front End
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    //policy.WithOrigins("http://127.0.0.1:5500")
                    policy.WithOrigins("https://localhost:5500")
                        .AllowCredentials()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });

                options.AddPolicy("AllowAngular", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                        .AllowCredentials()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            // Rejestracja serwisów
            builder.Services.AddScoped<ISongService, SongService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IJwtGenerationService, JwtGenerationService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddScoped<IRefreshTokenHasher, RefreshTokenHasher>();

            // Rejestracja kontekstu (dla SQL Server)
            builder.Services.AddDbContext<DataContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MusicAppDb"))
                .LogTo(Console.WriteLine, LogLevel.Information)
            );

            // Rejestracja seeder'a
            builder.Services.AddScoped<INoMusicAppSeeder, NoMusicAppSeeder>();

            // Rejestracja autentykacji i uwierzytelniania JWT
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();

                // Ensure database is created before seeding
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();

                    var retries = 10;
                    var delay = TimeSpan.FromSeconds(5);
                    var connected = false;

                    while (!connected && retries > 0)
                    {
                        try
                        {
                            Console.WriteLine("Trying to connect to SQL Server...");
                            dbContext.Database.Migrate();
                            connected = true;
                            Console.WriteLine("Database ready.");
                        }
                        catch (Exception ex)
                        {
                            retries--;
                            Console.WriteLine($"SQL Server not ready yet. Retries left: {retries}");
                            Console.WriteLine(ex.Message);
                            Thread.Sleep(delay);
                        }
                    }

                    if (!connected)
                        throw new Exception("Could not connect to SQL Server after multiple retries.");

                    if (!app.Environment.IsEnvironment("Testing"))
                    {
                        var seeder = scope.ServiceProvider.GetRequiredService<INoMusicAppSeeder>();
                        seeder.SeedData();
                    }
                }
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");
            app.UseCors("AllowAngular");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
