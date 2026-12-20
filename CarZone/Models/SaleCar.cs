namespace CarZone.Models;

// A car that the dealership sells.
public class SaleCar : Car
{
    public decimal SalePrice { get; set; }
    public bool IsSold { get; set; }

    public override string GetPriceLabel() => $"₪{SalePrice:N0}";
    public override bool CanBeOrdered() => IsAvailable && !IsSold;   // BR7
    public override ListingType GetListingType() => ListingType.Sale;
}
