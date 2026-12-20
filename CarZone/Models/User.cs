namespace CarZone.Models;

// A registered person: a customer or an admin. Table: Users.
public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";          // unique
    public string PasswordHash { get; set; } = "";   // never the plain password
    public string Phone { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Rental> Rentals { get; set; } = new();
    public List<PurchaseRequest> PurchaseRequests { get; set; } = new();

    // Used by BR4: 18+ to register, 21+ to rent.
    public int GetAge()
    {
        DateTime today = DateTime.Today;
        int age = today.Year - DateOfBirth.Year;
        if (DateOfBirth.Date > today.AddYears(-age)) age--;   // birthday not reached yet this year
        return age;
    }

    public bool IsAdmin() => Role == UserRole.Admin;
}
