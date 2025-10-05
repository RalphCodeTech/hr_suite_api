namespace Application.DTOs
{
    public class UpdateRequestDto
    {
        public int Id { get; set; }
        public string? Comment { get; set; }
        public bool IsApproved { get; set; }
    }
}
