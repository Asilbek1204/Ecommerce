namespace WebApi.Shared.DTO;

public class ReviewReadDto
{
    public int Id { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public int UserId { get; set; } 
}
