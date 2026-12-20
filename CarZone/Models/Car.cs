namespace CarZone.Models;

// Base class of every car. It is abstract: a car is always
// a RentalCar or a SaleCar, never just a "Car".
// Both child classes are saved in the same table (Cars) - this is called TPH.
// The column ListingType ("Rental" / "Sale") tells EF which class each row is.
public abstract class Car
{
    public int CarId { get; set; }

    public int ModelId { get; set; }          // FK -> CarModels
    public CarModel Model { get; set; } = null!;

    public int Year { get; set; }
    public string Color { get; set; } = "";
    public FuelType FuelType { get; set; }
    public Transmission Transmission { get; set; }
    public int Mileage { get; set; }          // km
    public string LicensePlate { get; set; } = "";   // unique
    public bool IsAvailable { get; set; } = true;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<CarImage> Images { get; set; } = new();
    public List<CarFeature> CarFeatures { get; set; } = new();

    // Each child class decides how its price looks and when it can be ordered.
    public abstract string GetPriceLabel();
    public abstract bool CanBeOrdered();
    public abstract ListingType GetListingType();

    // Needs Model and Model.Brand to be loaded (Include in the query).
    public string GetTitle() => $"{Model.Brand.Name} {Model.Name} {Year}";

    // The main photo, or a default picture when the car has no photos yet.
    public string GetMainImageUrl()
    {
        CarImage? main = Images.FirstOrDefault(i => i.IsMain) ?? Images.FirstOrDefault();
        return main?.Url ?? "/images/car-placeholder.svg";
    }
}
