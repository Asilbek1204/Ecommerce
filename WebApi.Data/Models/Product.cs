using System.ComponentModel.DataAnnotations;
using WebApi.Shared.Enums;

namespace WebApi.Data.Models;

public class Product : IEntity
{
    public int Id { get; set; }
    [Required]
    [StringLength(25, MinimumLength = 3)]
    public string Name { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int? Discount { get; set; } = 0;

    [StringLength(100)]
    public string Description { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public Color? Color { get; set; } = null;

    public Size? Size { get; set; } = null;

    public int? CategoryId { get; set; }
    public Category Category { get; set; }

    public List<Review> Reviews { get; set; } = new();



}
