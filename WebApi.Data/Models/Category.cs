using System.ComponentModel.DataAnnotations;

namespace WebApi.Data.Models;

public class Category : IEntity
{
    public int Id { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Product>? Products { get; set; }
  
}
