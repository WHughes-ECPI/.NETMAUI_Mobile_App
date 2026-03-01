using AuthAPI.Models;
using AuthAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Services;

public class UserService : IUserService
{
    private readonly AuthDbContext _db;
    public UserService(AuthDbContext db)
    {
        _db = db;
    }
    
    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
    }

    public async Task<(bool ok, string message, User? user)> CreateUserAsync(User req)
    {
        var name = (req.Name ?? "").Trim();
        var email = (req.Email ?? "").Trim();
        var password = (req.Password ?? "").Trim();
        var phone = (req.Phone ?? "").Trim();

        if(string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(phone))
            return (false, "All fields are required", null);

        var exists = await _db.Users.AnyAsync(u => u.Email == email);
        if(exists)
            return (false, "Email is already registered", null);

        var user = new User { Name = name, Email = email, Password = password, Phone = phone };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, "User Account created successfully", user);
    }
}
