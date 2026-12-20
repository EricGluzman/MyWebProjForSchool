namespace CarZone.Models;

// All the enums of the project in one file.
// In the database they are saved as text (for example "Pending"), not as numbers,
// so the tables are easy to read. This is set in CarZoneDbContext.

public enum UserRole { Customer, Admin }

public enum OrderStatus { Pending, Approved, Rejected, Cancelled, Returned }

// Tells which class a row in the Cars table is (the TPH "discriminator").
public enum ListingType { Rental, Sale }

public enum CarType { Sedan, Hatchback, SUV, Minivan, Coupe, Pickup }

public enum FuelType { Gasoline, Diesel, Hybrid, Electric }

public enum Transmission { Automatic, Manual }
