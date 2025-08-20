
using System.ComponentModel.DataAnnotations;
using WebApi.Shared.Enums;

namespace WebApi.Shared.DTO;

public class ProductCreateDto
{
    [Required]
    [StringLength(25, MinimumLength = 3, ErrorMessage = "Name uzunligi 3 dan 10 gacha bo‘lishi kerak.")]
    public string Name { get; set; }

    public int CategoryId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Narx manfiy bo‘lmasligi kerak.")]
    public decimal Price { get; set; }

    [Range(0,100, ErrorMessage = "Chegirma 0 dan 100 gacha bo‘lishi kerak.")]
    public int Discount { get; set; } = 0;

    [Range(0, int.MaxValue, ErrorMessage = "Stock manfiy bo‘lmasligi kerak.")]  
    public int Stock { get; set; }

    public string? Description { get; set; }

    [EnumDataType(typeof(Color))]
    public Color Color { get; set; } = Color.White;

    [EnumDataType(typeof(Size))]
    public Size Size { get; set; }
}
