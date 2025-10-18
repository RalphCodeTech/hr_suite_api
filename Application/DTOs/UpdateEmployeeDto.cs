namespace Application.DTOs
{
    public class UpdateEmployeeDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateOnly ContractStartDate { get; set; }
        public int ManagerId { get; set; }
        public int DepartmentId { get; set; }
        public int Salary { get; set; }
        public bool IsHeadOfDepartment { get; set; }
        public string Role { get; set; }
        public double AnnualLeaveBalance { get; set; }
        public double SickLeaveBalance { get; set; }
        
    }
}
