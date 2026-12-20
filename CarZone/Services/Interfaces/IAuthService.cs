using System.Security.Claims;
using CarZone.Models;
using CarZone.ViewModels;

namespace CarZone.Services.Interfaces;

public interface IAuthService
{
    Task<bool> EmailExistsAsync(string email);

    // Creates a new Customer with a hashed password.
    Task<User> RegisterAsync(RegisterViewModel model);

    // Returns the user if the email and password are correct, otherwise null.
    Task<User?> ValidateLoginAsync(string email, string password);

    // The "identity card" saved in the login cookie: id, name, email and role.
    ClaimsPrincipal CreatePrincipal(User user);
}
