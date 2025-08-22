namespace WebApi.Logic.Interfaces
{
    public interface IUserContext
    {
        int UserId { get; }
        bool IsAdmin { get; }
    }
}
