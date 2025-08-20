

using WebApi.Shared.Enums;

namespace WebApi.Shared.DTO;

public class ProductFilterDto
{

    public decimal MaxPrice { get; set; } = decimal.MaxValue; 
    public decimal MinPrice { get; set; } = decimal.MinValue;
    public string? Query { get; set; } = string.Empty;
    public Color? Color { get; set; } = null;
    public Size? Size { get; set; } = null;
    public int? CategoryId { get; set; }

    public int? Limit { get; set; }
    public int? Offset { get; set; }
}
