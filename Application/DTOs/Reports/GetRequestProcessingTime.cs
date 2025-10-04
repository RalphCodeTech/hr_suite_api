namespace Application.DTOs.Reports
{
    public class PendingRequestsDashboardDto
    {
        public int TotalPending { get; set; }
        public int PendingManager { get; set; }
        public int PendingHR { get; set; }
        public List<AgingBucketDto> AgingBuckets { get; set; }
        public List<PendingRequestDetailDto> UrgentRequests { get; set; }
    }

    public class AgingBucketDto
    {
        public string Bucket { get; set; } // "0-3 days", "3-7 days", ">7 days"
        public int Count { get; set; }
    }
}
