namespace CarZone.Models;

// A rental request. Table: Rentals.
public class Rental : OrderBase
{
    public int RentalId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int GetDays() => (EndDate.Date - StartDate.Date).Days;

    // BR2: two rentals overlap if one starts before the other ends.
    public bool OverlapsWith(DateTime start, DateTime end) =>
        start.Date < EndDate.Date && end.Date > StartDate.Date;

    public void MarkReturned()
    {
        if (Status != OrderStatus.Approved)
            throw new InvalidOperationException("Only an approved rental can be returned.");
        Status = OrderStatus.Returned;
    }

    // BR5: a customer can cancel only while the rental is still Pending.
    public override bool CanBeCancelled() => Status == OrderStatus.Pending;
}
