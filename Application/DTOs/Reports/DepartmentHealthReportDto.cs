namespace Application.DTOs.Reports
{
    public class DepartmentHealthReportDto
    {
        public List<DepartmentHealthDto> Departments { get; set; }
    }

    public class DepartmentHealthDto
    {
        public string Department { get; set; }
        public int HealthScore { get; set; } // 0-100
        public double TurnoverRate { get; set; }
        public double AverageLeaveBalance { get; set; }
        public int RequestVolume { get; set; }
        public string HealthStatus { get; set; } // "Healthy", "Warning", "Critical"
    }
}
