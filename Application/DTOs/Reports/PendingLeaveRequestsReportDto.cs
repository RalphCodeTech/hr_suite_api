namespace Application.DTOs.Reports
{
    public class PendingLeaveRequestsReportDto
    {
        public int TotalPending { get; set; }
        public int PendingManager { get; set; }
        public int PendingHR { get; set; }
        public int UrgentRequests { get; set; } // Start date within 7 days
        public List<PendingRequestDetailDto> Requests { get; set; }
    }

    public class PendingRequestDetailDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string RequestType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public double TotalDays { get; set; }
        public string Status { get; set; } // "PendingManager", "PendingHR"
        public int DaysPending { get; set; }
        public bool IsUrgent { get; set; }
        public string Department { get; set; }
    }
}
