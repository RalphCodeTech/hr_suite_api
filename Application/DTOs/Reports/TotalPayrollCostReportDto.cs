namespace Application.DTOs.Reports
{
    public class TotalPayrollCostReportDto
    {
        public double TotalSalaryUSD { get; set; }
        public double TotalAllowances { get; set; }
        public double TotalExpenses { get; set; }
        public double NetPayroll { get; set; }
        public List<PayrollCostByDepartmentDto> ByDepartment { get; set; }
        public double MonthOverMonthChange { get; set; }
        public List<MonthlyPayrollDto> MonthlyTrend { get; set; } // Last 12 months
    }

    public class PayrollCostByDepartmentDto
    {
        public string Department { get; set; }
        public double TotalUSD { get; set; }
        public double TotalAllowances { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class MonthlyPayrollDto
    {
        public string Month { get; set; } // "2025-01"
        public double TotalCost { get; set; }
    }
}
