using System.ComponentModel.DataAnnotations;

namespace WebApi.Shared.DTO;

public class CategoryCreateDto
{
    [Required(ErrorMessage = "Name bush bulmasligi kerak")]
    [MinLength(2, ErrorMessage = "Name uzunligi kamida 2 ta belgi bulishi kerak")]
    public string Name { get; set; } = string.Empty;
}
