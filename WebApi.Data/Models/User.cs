namespace WebApi.Data.Models;

public class User : IEntity
{
    public int Id { get; set; }

    public string FullName { get; set; }

    public string UserName { get; set; }

    public string PhoneNumber { get; set; }

    public string PasswordHash { get; set; }

    public ICollection<Review> Reviews { get; set; } = [];
}
