namespace Application.DTOs.Reports
{
    public class LeaveBalanceSummaryReportDto
    {
        public double TotalAnnualLeaveBalance { get; set; }
        public double TotalSickLeaveBalance { get; set; }
        public double AverageAnnualLeavePerEmployee { get; set; }
        public double AverageSickLeavePerEmployee { get; set; }
        public List<DepartmentLeaveBalanceDto> ByDepartment { get; set; }
        public int EmployeesWithLowBalance { get; set; } // < 5 days
        public int EmployeesWithHighBalance { get; set; } // > 20 days
    }

    public class DepartmentLeaveBalanceDto
    {
        public string Department { get; set; }
        public double AverageAnnualLeave { get; set; }
        public double AverageSickLeave { get; set; }
        public int EmployeeCount { get; set; }
    }
}
