namespace Application.DTOs.Reports
{
    public class SalaryDistributionReportDto
    {
        public double MinSalaryUSD { get; set; }
        public double MaxSalaryUSD { get; set; }
        public double AverageSalaryUSD { get; set; }
        public double MedianSalaryUSD { get; set; }
        public List<SalaryDistributionByDepartmentDto> ByDepartment { get; set; }
        public List<SalaryDistributionByPositionDto> ByPosition { get; set; }
    }

    public class SalaryDistributionByDepartmentDto
    {
        public string Department { get; set; }
        public double MinSalary { get; set; }
        public double MaxSalary { get; set; }
        public double AverageSalary { get; set; }
    }

    public class SalaryDistributionByPositionDto
    {
        public string Position { get; set; }
        public double MinSalary { get; set; }
        public double MaxSalary { get; set; }
        public double AverageSalary { get; set; }
    }
}
