using System.Security.Claims;
using CarZone.Data;
using CarZone.Models;
using CarZone.Services.Interfaces;
using CarZone.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarZone.Services;

public class AuthService : IAuthService
{
    private readonly CarZoneDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(CarZoneDbContext db) => _db = db;

    // Emails are saved in lower case, so "Dana@Mail.com" and "dana@mail.com" are the same user.
    private static string Normalize(string email) => email.Trim().ToLowerInvariant();

    public async Task<bool> EmailExistsAsync(string email)
    {
        string normalized = Normalize(email);
        return await _db.Users.AnyAsync(u => u.Email == normalized);
    }

    public async Task<User> RegisterAsync(RegisterViewModel model)
    {
        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = Normalize(model.Email),
            Phone = model.Phone.Trim(),
            DateOfBirth = model.DateOfBirth!.Value.Date,
            Role = UserRole.Customer          // public registration always creates a customer
        };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> ValidateLoginAsync(string email, string password)
    {
        string normalized = Normalize(email);
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalized);
        if (user == null)
            return null;

        PasswordVerificationResult result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public ClaimsPrincipal CreatePrincipal(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())   // "Customer" or "Admin"
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
