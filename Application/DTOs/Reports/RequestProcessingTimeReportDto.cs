namespace Application.DTOs.Reports
{
    public class RequestProcessingTimeReportDto
    {
        public double AverageProcessingTimeDays { get; set; }
        public double AverageManagerApprovalTime { get; set; }
        public double AverageHRApprovalTime { get; set; }
        public List<ProcessingTimeByTypeDto> ByRequestType { get; set; }
        public List<ProcessingTimeByManagerDto> ByManager { get; set; }
        public int RequestsExceedingSLA { get; set; } // > 3 days
    }

    public class ProcessingTimeByTypeDto
    {
        public string RequestType { get; set; }
        public double AverageProcessingTime { get; set; }
    }

    public class ProcessingTimeByManagerDto
    {
        public string ManagerName { get; set; }
        public double AverageApprovalTime { get; set; }
        public int RequestsProcessed { get; set; }
    }
}
