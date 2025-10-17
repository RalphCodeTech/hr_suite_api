namespace Application.DTOs
{
    public class UnregisterNotificationTokenDto
    {
        public int ProfileId { get; set; }
        public required string FcmToken { get; set; }
    }
}
