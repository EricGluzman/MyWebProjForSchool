namespace CarZone.Models;

// A car maker, for example Toyota. Table: Brands.
public class Brand
{
    public int BrandId { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public string? LogoUrl { get; set; }

    // One brand has many models (1 : N).
    public List<CarModel> Models { get; set; } = new();
}
