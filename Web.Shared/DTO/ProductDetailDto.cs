using System.ComponentModel.DataAnnotations;
using WebApi.Shared.Enums;

namespace WebApi.Shared.DTO;

public class ProductDetailDto
{
    [Required]
    public int Id { get; set; }

    public string Name { get; set; }

    public int CategoryId { get; set; }

    public decimal Price { get; set; }

    public int Discount { get; set; } = 0;

    public int Stock { get; set; }

    public string? Description { get; set; }
    public Color Color { get; set; } = Color.White;

    public Size Size { get; set; }
    public List<ReviewReadDto> Reviews { get; set; } = [];
    public double AverageRating { get; set; } = 0.0;
    public int ReviewsCount { get; set; }


}

