namespace Application.DTOs.Reports
{
    public class LeaveApprovalRateReportDto
    {
        public int TotalRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public double ApprovalRate { get; set; } // Percentage
        public double RejectionRate { get; set; } // Percentage
        public double AverageProcessingTimeDays { get; set; }
        public List<ApprovalRateByTypeDto> ByRequestType { get; set; }
        public List<RejectionReasonDto> RejectionReasons { get; set; }
    }

    public class ApprovalRateByTypeDto
    {
        public string RequestType { get; set; }
        public int TotalRequests { get; set; }
        public double ApprovalRate { get; set; }
    }

    public class RejectionReasonDto
    {
        public string Reason { get; set; }
        public int Count { get; set; }
    }
}
