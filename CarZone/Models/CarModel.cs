namespace CarZone.Models;

// A model of a brand, for example Toyota Corolla. Table: CarModels.
public class CarModel
{
    public int ModelId { get; set; }

    public int BrandId { get; set; }          // FK -> Brands
    public Brand Brand { get; set; } = null!;

    public string Name { get; set; } = "";
    public CarType CarType { get; set; }
    public int Seats { get; set; }

    // One model can have several cars in the dealership (1 : N).
    public List<Car> Cars { get; set; } = new();
}
