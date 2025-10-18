namespace Application.DTOs
{
    public class EmployeeDetailsDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string? Manager { get; set; }
        public string Role { get; set; }
        public DateTime ContractStartDate { get; set; }
        public string? ProfilePicture { get; set; }

        // Sensitive fields
        public string? MobileNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Salary { get; set; }
        public decimal? AnnualLeaveBalance { get; set; }
        public decimal? SickLeaveBalance { get; set; }
    }
}
