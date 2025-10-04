namespace Application.DTOs.Reports
{
    public class ApprovalBottlenecksReportDto
    {
        public List<ManagerBottleneckDto> Managers { get; set; }
        public int HRPendingCount { get; set; }
        public double HRAverageApprovalTime { get; set; }
    }

    public class ManagerBottleneckDto
    {
        public string ManagerName { get; set; }
        public int PendingCount { get; set; }
        public double AverageApprovalTime { get; set; }
        public int RequestsOverSLA { get; set; } // > 3 days
        public string Department { get; set; }
    }
}
