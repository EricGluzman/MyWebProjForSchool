using CarZone.Models;
using CarZone.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarZone.Controllers;

// Feature 1 (browse cars) and feature 2 (car details). Open to everyone, also guests.
public class CarsController : Controller
{
    private readonly ICarService _cars;

    public CarsController(ICarService cars) => _cars = cars;

    // GET /Cars
    public async Task<IActionResult> Index()
    {
        List<Car> cars = await _cars.GetCatalogAsync();
        return View(cars);
    }

    // GET /Cars/Details/5
    public async Task<IActionResult> Details(int id)
    {
        Car? car = await _cars.GetDetailsAsync(id);
        if (car == null)
            return NotFound();   // no such car, or it is hidden (BR7)
        return View(car);
    }
}
