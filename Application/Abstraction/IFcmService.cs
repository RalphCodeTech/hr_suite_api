namespace Application.Abstraction
{
    public interface IFcmService
    {
        Task<bool> SendNotificationAsync(string fcmToken, string title, string body, object? data = null);
    }
}
