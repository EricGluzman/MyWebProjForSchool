using CarZone.Models;
using CarZone.Services.Interfaces;
using CarZone.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarZone.Controllers;

// Feature 4: register, log in, log out.
public class AccountController : Controller
{
    private readonly IAuthService _auth;

    public AccountController(IAuthService auth) => _auth = auth;

    // GET /Account/Register
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel());
    }

    // POST /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid && await _auth.EmailExistsAsync(model.Email))
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");

        if (!ModelState.IsValid)
            return View(model);   // show the form again with the errors

        User user = await _auth.RegisterAsync(model);
        await SignInAsync(user);
        TempData["Message"] = $"Welcome to CarZone, {user.FullName}!";
        return RedirectToAction("Index", "Cars");
    }

    // GET /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        User? user = await _auth.ValidateLoginAsync(model.Email, model.Password);
        if (user == null)
        {
            // Same message for a wrong email and a wrong password, so nobody can check which emails exist.
            ModelState.AddModelError("", "Wrong email or password.");
            return View(model);
        }

        await SignInAsync(user);

        // Go back to the page the user wanted, but only if it is inside our site.
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);
        return RedirectToAction("Index", "Cars");
    }

    // POST /Account/Logout
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // GET /Account/AccessDenied - shown when a logged-in user opens a page of another role.
    public IActionResult AccessDenied() => View();

    private async Task SignInAsync(User user)
    {
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                                      _auth.CreatePrincipal(user));
    }
}
