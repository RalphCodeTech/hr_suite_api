namespace Application.DTOs
{
    public class RegisterNotificationTokenDto
    {
        public int ProfileId { get; set; }
        public required string FcmToken { get; set; }
        public required string Platform { get; set; } // "ios", "android", "web"
    }
}
