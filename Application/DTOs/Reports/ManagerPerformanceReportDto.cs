namespace Application.DTOs.Reports
{
    public class ManagerPerformanceReportDto
    {
        public List<ManagerPerformanceDto> Managers { get; set; }
    }

    public class ManagerPerformanceDto
    {
        public string ManagerName { get; set; }
        public int TeamSize { get; set; }
        public int RequestsProcessed { get; set; }
        public double AverageApprovalTime { get; set; }
        public double TeamAverageLeaveBalance { get; set; }
        public double ApprovalRate { get; set; }
        public int PerformanceScore { get; set; } // 0-100
        public string Department { get; set; }
    }
}
