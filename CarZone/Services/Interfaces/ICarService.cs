using CarZone.Models;

namespace CarZone.Services.Interfaces;

public interface ICarService
{
    // Feature 1: all cars a guest can see (available and not sold - BR7).
    Task<List<Car>> GetCatalogAsync();

    // Feature 2: one car with its brand, photos and features. null = not found or hidden.
    Task<Car?> GetDetailsAsync(int carId);
}
