namespace Application.Abstraction
{
    public interface IUserAccessor
    {
        string GetUserId();
        string GetUserEmail();
    }
}
