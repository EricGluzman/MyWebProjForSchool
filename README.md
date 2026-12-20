# CarZone

A car rental and car selling website for many brands. School final project (Software Engineering, 5 units, Web Services track).

Built with ASP.NET Core MVC (.NET 9), Entity Framework Core and SQL Server (LocalDB).

## How to run (Windows, Visual Studio 2022)

1. Open `CarZone.sln` in Visual Studio 2022, version 17.12 or newer (with the "ASP.NET and web development" workload and the .NET 9 SDK).
2. Press **F5**.
   On the first run the site creates the database `CarZoneDb` in SQL Server LocalDB by itself (from the migrations)
   and fills it with demo cars and users.

The connection string is in `CarZone/appsettings.json` (`ConnectionStrings:CarZoneDb`).

## Demo accounts (for development only)

| Role     | Email                 | Password       |
|----------|-----------------------|----------------|
| Admin    | admin@carzone.local   | Admin123!      |
| Customer | dana@carzone.local    | Customer123!   |

A guest can also create a new customer account on the Register page.

## What works now

- **Database:** 9 tables (Users, Brands, CarModels, Cars, CarImages, Features, CarFeatures, Rentals, PurchaseRequests).
  `RentalCar` and `SaleCar` share the `Cars` table (TPH, column `ListingType`).
- **Feature 1 – Browse cars:** `/Cars` shows all cars that are available and not sold (rule BR7).
- **Feature 2 – Car details:** `/Cars/Details/{id}` shows specs, price and features.
- **Feature 4 – Register and log in:** age 18+ check, hashed passwords, cookie login, the navbar changes by role
  (Guest / Customer / Admin).

## Database changes

After changing a model class, add a migration (Package Manager Console):

```
Add-Migration <Name> -OutputDir Data/Migrations
Update-Database
```

## Project documents

The full plan (English and Hebrew) is in `docs/`.
