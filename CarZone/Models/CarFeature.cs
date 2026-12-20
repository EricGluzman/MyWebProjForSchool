namespace CarZone.Models;

// Junction table between Cars and Features (many-to-many).
// The primary key is both columns together: (CarId, FeatureId).
public class CarFeature
{
    public int CarId { get; set; }
    public Car Car { get; set; } = null!;

    public int FeatureId { get; set; }
    public Feature Feature { get; set; } = null!;
}
