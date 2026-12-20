using CarZone.Data;
using CarZone.Models;
using CarZone.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarZone.Services;

public class CarService : ICarService
{
    private readonly CarZoneDbContext _db;

    public CarService(CarZoneDbContext db) => _db = db;

    // BR7: only cars that are available and not sold.
    private IQueryable<Car> VisibleCars() =>
        _db.Cars.Where(c => c.IsAvailable && !(c is SaleCar && ((SaleCar)c).IsSold));

    public async Task<List<Car>> GetCatalogAsync()
    {
        return await VisibleCars()
            .Include(c => c.Model).ThenInclude(m => m.Brand)
            .Include(c => c.Images)
            .OrderBy(c => c.Model.Brand.Name).ThenBy(c => c.Model.Name).ThenByDescending(c => c.Year)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Car?> GetDetailsAsync(int carId)
    {
        return await VisibleCars()
            .Include(c => c.Model).ThenInclude(m => m.Brand)
            .Include(c => c.Images)
            .Include(c => c.CarFeatures).ThenInclude(cf => cf.Feature)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CarId == carId);
    }
}
