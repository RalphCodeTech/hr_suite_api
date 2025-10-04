namespace Application.DTOs.Reports
{
    public class RequestTypeBreakdownReportDto
    {
        public int TotalRequests { get; set; }
        public List<RequestTypeStatDto> ByType { get; set; }
    }

    public class RequestTypeStatDto
    {
        public string RequestType { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
        public double TotalDays { get; set; }
        public double ApprovalRate { get; set; }
    }
}
