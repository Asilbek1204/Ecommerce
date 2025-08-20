namespace WebApi.Shared.DTO;

public class ProductReadDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int? Discount { get; set; } = 0;
    public string Description { get; set; }
    public double AverageRating { get; set; }
    public decimal FinalPrice => Discount.HasValue
        ? Price - (Price * Discount.Value / 100)
        : Price;
}
