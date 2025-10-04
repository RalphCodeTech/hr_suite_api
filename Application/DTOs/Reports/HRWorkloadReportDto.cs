namespace Application.DTOs.Reports
{
    public class HRWorkloadReportDto
    {
        public int TotalRequestsProcessed { get; set; }
        public double AverageProcessingTime { get; set; }
        public int CurrentPendingCount { get; set; }
        public List<DailyWorkloadDto> DailyWorkload { get; set; } // Last 30 days
        public List<RequestTypeWorkloadDto> ByRequestType { get; set; }
    }

    public class DailyWorkloadDto
    {
        public DateTime Date { get; set; }
        public int RequestsProcessed { get; set; }
    }

    public class RequestTypeWorkloadDto
    {
        public string RequestType { get; set; }
        public int Count { get; set; }
        public double AverageProcessingTime { get; set; }
    }
}
