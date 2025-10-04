namespace Application.DTOs
{
    public class ListOrganizationDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Manager { get; set; }
        public DateOnly ContractStartDate { get; set; }
        public string ProfilePicture { get; set; }
    }
}
