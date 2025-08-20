using System.ComponentModel.DataAnnotations;

namespace WebApi.Shared.DTO;

public class ReviewCreateDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(50),MinLength(10)]
    public string? Comment { get; set; }

    [Required]
    public int ProductId { get; set; }

}
