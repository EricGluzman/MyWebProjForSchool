namespace CarZone.Models;

// A photo of a car. Table: CarImages.
public class CarImage
{
    public int ImageId { get; set; }

    public int CarId { get; set; }            // FK -> Cars
    public Car Car { get; set; } = null!;

    public string Url { get; set; } = "";
    public bool IsMain { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.Now;
}
