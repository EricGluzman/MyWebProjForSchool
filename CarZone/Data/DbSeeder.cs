using CarZone.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarZone.Data;

// Fills an empty database with demo data, so the site works on any computer.
// Runs once when the site starts (see Program.cs). If there are already brands, it does nothing.
public static class DbSeeder
{
    public static async Task SeedAsync(CarZoneDbContext db)
    {
        if (await db.Brands.AnyAsync())
            return;   // already seeded

        // ---------- Brands and models ----------
        var toyota = new Brand { Name = "Toyota", Country = "Japan" };
        var hyundai = new Brand { Name = "Hyundai", Country = "South Korea" };
        var kia = new Brand { Name = "Kia", Country = "South Korea" };
        var mazda = new Brand { Name = "Mazda", Country = "Japan" };
        var tesla = new Brand { Name = "Tesla", Country = "USA" };

        var corolla = new CarModel { Brand = toyota, Name = "Corolla", CarType = CarType.Sedan, Seats = 5 };
        var rav4 = new CarModel { Brand = toyota, Name = "RAV4", CarType = CarType.SUV, Seats = 5 };
        var i20 = new CarModel { Brand = hyundai, Name = "i20", CarType = CarType.Hatchback, Seats = 5 };
        var tucson = new CarModel { Brand = hyundai, Name = "Tucson", CarType = CarType.SUV, Seats = 5 };
        var picanto = new CarModel { Brand = kia, Name = "Picanto", CarType = CarType.Hatchback, Seats = 4 };
        var sportage = new CarModel { Brand = kia, Name = "Sportage", CarType = CarType.SUV, Seats = 5 };
        var mazda3 = new CarModel { Brand = mazda, Name = "Mazda3", CarType = CarType.Sedan, Seats = 5 };
        var cx5 = new CarModel { Brand = mazda, Name = "CX-5", CarType = CarType.SUV, Seats = 5 };
        var model3 = new CarModel { Brand = tesla, Name = "Model 3", CarType = CarType.Sedan, Seats = 5 };
        var modelY = new CarModel { Brand = tesla, Name = "Model Y", CarType = CarType.SUV, Seats = 5 };

        db.Brands.AddRange(toyota, hyundai, kia, mazda, tesla);
        db.CarModels.AddRange(corolla, rav4, i20, tucson, picanto, sportage, mazda3, cx5, model3, modelY);

        // ---------- Features ----------
        var gps = new Feature { Name = "GPS" };
        var bluetooth = new Feature { Name = "Bluetooth" };
        var carplay = new Feature { Name = "Apple CarPlay" };
        var camera = new Feature { Name = "Reverse camera" };
        var sunroof = new Feature { Name = "Sunroof" };
        var heatedSeats = new Feature { Name = "Heated seats" };
        var cruise = new Feature { Name = "Cruise control" };
        var childSeat = new Feature { Name = "Child seat" };
        db.Features.AddRange(gps, bluetooth, carplay, camera, sunroof, heatedSeats, cruise, childSeat);

        // ---------- Cars for rent ----------
        var rentalCars = new List<RentalCar>
        {
            Rent(corolla, 2024, "White", FuelType.Hybrid, 12000, "12-345-67", 270, "Quiet and economical hybrid, great for the city.", gps, bluetooth, camera),
            Rent(i20, 2023, "Red", FuelType.Gasoline, 25000, "23-456-78", 180, "Small and easy to park.", bluetooth),
            Rent(picanto, 2024, "Blue", FuelType.Gasoline, 8000, "34-567-89", 150, "The cheapest way to get around.", bluetooth, carplay),
            Rent(tucson, 2024, "Gray", FuelType.Hybrid, 15000, "45-678-90", 380, "Family SUV with a big trunk.", gps, camera, cruise, childSeat),
            Rent(cx5, 2023, "Black", FuelType.Gasoline, 30000, "56-789-01", 360, "Comfortable SUV for long trips.", gps, bluetooth, camera, cruise),
            Rent(model3, 2025, "White", FuelType.Electric, 5000, "67-890-12", 450, "Electric, fast and full of technology.", gps, carplay, heatedSeats, sunroof),
            // Not available (for example in the garage). BR7: it must NOT appear in the catalog.
            Rent(mazda3, 2022, "Silver", FuelType.Gasoline, 60000, "78-901-23", 220, "In maintenance.", bluetooth),
        };
        rentalCars[^1].IsAvailable = false;

        // ---------- Cars for sale ----------
        var saleCars = new List<SaleCar>
        {
            Sell(rav4, 2022, "Green", FuelType.Hybrid, 48000, "89-012-34", 158000, "One owner, full service history.", gps, camera, cruise),
            Sell(sportage, 2023, "White", FuelType.Gasoline, 22000, "90-123-45", 142000, "Like new, still under warranty.", bluetooth, carplay, camera),
            Sell(modelY, 2024, "Blue", FuelType.Electric, 15000, "11-222-33", 215000, "Long Range version.", gps, carplay, heatedSeats, sunroof),
            Sell(mazda3, 2021, "Red", FuelType.Gasoline, 70000, "22-333-44", 89000, "Good first car.", bluetooth),
            // Already sold. BR7: it must NOT appear in the catalog.
            Sell(corolla, 2020, "Black", FuelType.Gasoline, 95000, "33-444-55", 72000, "Sold.", bluetooth),
        };
        saleCars[^1].IsSold = true;

        db.Cars.AddRange(rentalCars);
        db.Cars.AddRange(saleCars);

        // ---------- Users ----------
        // DEMO accounts for development only. The passwords are written in README.md.
        var hasher = new PasswordHasher<User>();
        var admin = new User
        {
            FullName = "CarZone Admin",
            Email = "admin@carzone.local",
            Phone = "050-0000000",
            DateOfBirth = new DateTime(1990, 1, 1),
            Role = UserRole.Admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var customer = new User
        {
            FullName = "Dana Levi",
            Email = "dana@carzone.local",
            Phone = "052-1234567",
            DateOfBirth = new DateTime(2000, 5, 15),
            Role = UserRole.Customer
        };
        customer.PasswordHash = hasher.HashPassword(customer, "Customer123!");

        db.Users.AddRange(admin, customer);

        await db.SaveChangesAsync();
    }

    // Small helpers so every car above fits in one line.
    private static RentalCar Rent(CarModel model, int year, string color, FuelType fuel, int km,
        string plate, decimal dailyPrice, string description, params Feature[] features)
    {
        var car = new RentalCar { DailyPrice = dailyPrice };
        Fill(car, model, year, color, fuel, km, plate, description, features);
        return car;
    }

    private static SaleCar Sell(CarModel model, int year, string color, FuelType fuel, int km,
        string plate, decimal salePrice, string description, params Feature[] features)
    {
        var car = new SaleCar { SalePrice = salePrice };
        Fill(car, model, year, color, fuel, km, plate, description, features);
        return car;
    }

    private static void Fill(Car car, CarModel model, int year, string color, FuelType fuel, int km,
        string plate, string description, Feature[] features)
    {
        car.Model = model;
        car.Year = year;
        car.Color = color;
        car.FuelType = fuel;
        car.Transmission = Transmission.Automatic;
        car.Mileage = km;
        car.LicensePlate = plate;
        car.Description = description;
        foreach (Feature f in features)
            car.CarFeatures.Add(new CarFeature { Feature = f });
    }
}
