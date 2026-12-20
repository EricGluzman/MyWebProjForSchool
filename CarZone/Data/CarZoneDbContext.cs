using CarZone.Models;
using Microsoft.EntityFrameworkCore;

namespace CarZone.Data;

// The connection between the C# classes and the SQL Server database.
// Every DbSet is a table. OnModelCreating adds the rules that EF cannot guess.
public class CarZoneDbContext : DbContext
{
    public CarZoneDbContext(DbContextOptions<CarZoneDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<CarModel> CarModels => Set<CarModel>();
    public DbSet<Car> Cars => Set<Car>();                 // RentalCar + SaleCar
    public DbSet<CarImage> CarImages => Set<CarImage>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<CarFeature> CarFeatures => Set<CarFeature>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ---------- Users ----------
        mb.Entity<User>(e =>
        {
            e.HasKey(u => u.UserId);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.Property(u => u.Phone).HasMaxLength(20);
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- Brands and CarModels ----------
        mb.Entity<Brand>(e =>
        {
            e.HasKey(b => b.BrandId);
            e.HasIndex(b => b.Name).IsUnique();
            e.Property(b => b.Name).HasMaxLength(50).IsRequired();
            e.Property(b => b.Country).HasMaxLength(50);
        });

        mb.Entity<CarModel>(e =>
        {
            e.HasKey(m => m.ModelId);
            e.Property(m => m.Name).HasMaxLength(50).IsRequired();
            e.Property(m => m.CarType).HasConversion<string>().HasMaxLength(20);
            e.HasOne(m => m.Brand).WithMany(b => b.Models)
             .HasForeignKey(m => m.BrandId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Cars (TPH: RentalCar and SaleCar in one table) ----------
        mb.Entity<Car>(e =>
        {
            e.HasKey(c => c.CarId);
            e.HasDiscriminator<ListingType>("ListingType")
             .HasValue<RentalCar>(ListingType.Rental)
             .HasValue<SaleCar>(ListingType.Sale);
            e.Property<ListingType>("ListingType").HasConversion<string>().HasMaxLength(10);

            e.HasIndex(c => c.LicensePlate).IsUnique();
            e.Property(c => c.LicensePlate).HasMaxLength(15).IsRequired();
            e.Property(c => c.Color).HasMaxLength(30);
            e.Property(c => c.Description).HasMaxLength(1000);
            e.Property(c => c.FuelType).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Transmission).HasConversion<string>().HasMaxLength(20);

            e.HasOne(c => c.Model).WithMany(m => m.Cars)
             .HasForeignKey(c => c.ModelId)
             .OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<RentalCar>().Property(c => c.DailyPrice).HasPrecision(10, 2);
        mb.Entity<SaleCar>().Property(c => c.SalePrice).HasPrecision(12, 2);

        // ---------- CarImages ----------
        mb.Entity<CarImage>(e =>
        {
            e.HasKey(i => i.ImageId);
            e.Property(i => i.Url).HasMaxLength(500).IsRequired();
            e.HasOne(i => i.Car).WithMany(c => c.Images)
             .HasForeignKey(i => i.CarId)
             .OnDelete(DeleteBehavior.Cascade);   // photos go with their car
        });

        // ---------- Features and the junction table CarFeatures ----------
        mb.Entity<Feature>(e =>
        {
            e.HasKey(f => f.FeatureId);
            e.HasIndex(f => f.Name).IsUnique();
            e.Property(f => f.Name).HasMaxLength(50).IsRequired();
        });

        mb.Entity<CarFeature>(e =>
        {
            e.HasKey(cf => new { cf.CarId, cf.FeatureId });   // composite primary key
            e.HasOne(cf => cf.Car).WithMany(c => c.CarFeatures)
             .HasForeignKey(cf => cf.CarId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(cf => cf.Feature).WithMany(f => f.CarFeatures)
             .HasForeignKey(cf => cf.FeatureId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Rentals ----------
        mb.Entity<Rental>(e =>
        {
            e.HasKey(r => r.RentalId);
            e.Property(r => r.TotalPrice).HasPrecision(10, 2);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.User).WithMany(u => u.Rentals)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Car).WithMany()
             .HasForeignKey(r => r.CarId)
             .OnDelete(DeleteBehavior.Restrict);   // BR8: a car with orders cannot be deleted
        });

        // ---------- PurchaseRequests ----------
        mb.Entity<PurchaseRequest>(e =>
        {
            e.HasKey(p => p.RequestId);
            e.Property(p => p.TotalPrice).HasPrecision(12, 2);
            e.Property(p => p.Notes).HasMaxLength(500);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(p => p.User).WithMany(u => u.PurchaseRequests)
             .HasForeignKey(p => p.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Car).WithMany()
             .HasForeignKey(p => p.CarId)
             .OnDelete(DeleteBehavior.Restrict);   // BR8
        });
    }
}
