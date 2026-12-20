using System.ComponentModel.DataAnnotations;

namespace CarZone.ViewModels;

// The data of the Log in form.
public class LoginViewModel
{
    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "This is not a valid email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    // The page the user wanted before they were sent to log in.
    public string? ReturnUrl { get; set; }
}
