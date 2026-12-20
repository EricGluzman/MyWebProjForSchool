namespace CarZone.Models;

// A car that customers rent by the day.
public class RentalCar : Car
{
    public decimal DailyPrice { get; set; }

    // BR3: price = days x daily price, 10% off for 7 days or more.
    public decimal CalculatePrice(DateTime start, DateTime end)
    {
        int days = (end.Date - start.Date).Days;
        decimal price = days * DailyPrice;
        return days >= 7 ? price * 0.9m : price;
    }

    public override string GetPriceLabel() => $"₪{DailyPrice:N0} / day";
    public override bool CanBeOrdered() => IsAvailable;
    public override ListingType GetListingType() => ListingType.Rental;
}
