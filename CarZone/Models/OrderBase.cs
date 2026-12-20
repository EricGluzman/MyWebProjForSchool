namespace CarZone.Models;

// What every request has (a rental or a purchase request).
// This class is NOT a table: Rental and PurchaseRequest each get their own table
// with these columns inside it.
public abstract class OrderBase
{
    public int UserId { get; set; }           // FK -> Users
    public User User { get; set; } = null!;

    public int CarId { get; set; }            // FK -> Cars
    public Car Car { get; set; } = null!;

    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public void Approve()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only a pending request can be approved.");
        Status = OrderStatus.Approved;
    }

    public void Reject()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only a pending request can be rejected.");
        Status = OrderStatus.Rejected;
    }

    public void Cancel()
    {
        if (!CanBeCancelled())
            throw new InvalidOperationException("This request can no longer be cancelled.");
        Status = OrderStatus.Cancelled;
    }

    public abstract bool CanBeCancelled();
}
