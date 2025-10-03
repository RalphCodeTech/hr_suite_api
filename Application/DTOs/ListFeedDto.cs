namespace Application.DTOs
{
    public class ListFeedDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int ProfileId { get; set; }
        public string JobTitle { get; set; }
        public DateTime CreatedTime { get; set; }
        public string ProfilePicture { get; set; }
        public string Text { get; set; }
        public List<string> Media { get; set; }
    }
}
