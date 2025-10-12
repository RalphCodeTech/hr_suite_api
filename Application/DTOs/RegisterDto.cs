namespace Application.DTOs
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string MobileNumber { get; set; }
        public int DepartmentId { get; set; }
        public int ManagerId { get; set; }
        public decimal LeaveBalance { get; set; }
        public decimal SickBalance { get; set; }
        public DateOnly ContractStartDate { get; set; }
        public bool IsHeadOfDepartment { get; set; } = false;
        public string Role { get; set; }
        public int Salary { get; set; }
    }
}
