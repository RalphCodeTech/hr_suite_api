namespace Application.DTOs
{
    public class AccountDetailsDto
    {
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Manager { get; set; }
        public DateTime ContractStartDate { get; set; }
        public string ProfilePicture { get; set; }
        public double AnnualLeaveBalance { get; set; }
        public double SickLeaveBalance { get; set; }
    }
}