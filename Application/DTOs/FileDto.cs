namespace Application.DTOs
{
    public class FileDto
    {
        public int Id { get; set; }
        public string FileUrl { get; set; }
        public string AttachmentType { get; set; }
        public int RecordId { get; set; }
        public int RecordTypeId { get; set; }
    }
}
