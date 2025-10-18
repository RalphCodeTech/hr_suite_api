namespace Application.Abstraction
{
    public interface IFcmService
    {
        Task SendNotificationAsync(string fcmToken, string title, string body, object? data = null);
    }
}
