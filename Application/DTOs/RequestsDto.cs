namespace Application.DTOs
{
    public class RequestsDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool IsFromHalfDay { get; set; }
        public bool IstoHalfDay { get; set; }
    }
}
