namespace Application.DTOs
{
    public class CreateRequestDto
    {
        public int ProfileId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalDays { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public int ManagerStatusId { get; set; } = 2;
        public int HrStatusId { get; set; } = 2;
        public DateTime HrResponseDate { get; set; }
        public DateTime ManagerResponseDate { get; set; }
        public string? Notes { get; set; }
        public int RequestTypeId { get; set; }
        public bool IsFromHalfDay { get; set; }
        public bool? IsFromAM { get; set; }
        public bool IsToHalfDay { get; set; }
        public bool? IsToAM { get; set; }
    }
}
