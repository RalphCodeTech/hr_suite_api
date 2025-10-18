namespace Domain
{
    public class NotificationToken
    {
        public int Id { get; set; }
        public required string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public required int ProfileId { get; set; }
        public Profile? Profile { get; set; }
        public required string FcmToken { get; set; }
        public required string Platform { get; set; }
        public string? DeviceId { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastUsedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
