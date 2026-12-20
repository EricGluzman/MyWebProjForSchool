using System.ComponentModel.DataAnnotations;

namespace CarZone.ViewModels;

// The data of the Register form, with its validation rules.
public class RegisterViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "This is not a valid email.")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^05\d-?\d{7}$", ErrorMessage = "Phone must look like 050-1234567.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter your date of birth.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please choose a password.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "The password needs at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please type the password again.")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    // BR4: you must be 18 or older to register.
    // (Later this becomes the validation class MinimumAgeAttribute - extension, section 9.)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth == null)
            yield break;

        DateTime today = DateTime.Today;
        if (DateOfBirth.Value.Date > today)
            yield return new ValidationResult("The date of birth cannot be in the future.", new[] { nameof(DateOfBirth) });
        else if (DateOfBirth.Value.Date > today.AddYears(-18))
            yield return new ValidationResult("You must be at least 18 years old to register.", new[] { nameof(DateOfBirth) });
    }
}
