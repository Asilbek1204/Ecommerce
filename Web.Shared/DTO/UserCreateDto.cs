using System.ComponentModel.DataAnnotations;

namespace WebApi.Shared.DTO;

public class UserCreateDto
{
    [Required]
    public string FullName { get; set; }

    [Required]
    public string UserName { get; set; }

    [Phone]
    public string PhoneNumber { get; set; }

    [Required]
    public string Password { get; set; }
}
