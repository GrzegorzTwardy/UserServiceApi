using Microsoft.EntityFrameworkCore;
using NoMusicAppApi.Data;
using NoMusicAppApi.Models;

namespace NoMusicAppApi.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllUsers(); // GET
    Task<User?> GetUserById(Guid id); // GET by ID
    Task AddUser(User user); // POST
    Task<bool> UpdateUser(Guid id, User user); // PUT
    Task<bool> DeleteUser(Guid id); // DELETE
}

public class UserService : IUserService
{
    private readonly DataContext _context;

    public UserService(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllUsers()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetUserById(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task AddUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateUser(Guid id, User user)
    {
        if (user == null)
        {
            return false;
        }

        var existingUser = await _context.Users.FirstOrDefaultAsync(s => s.Id == id);

        if (existingUser == null)
        {
            return false;
        }
        _context.Entry(existingUser).CurrentValues.SetValues(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteUser(Guid id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return false;
        }
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
