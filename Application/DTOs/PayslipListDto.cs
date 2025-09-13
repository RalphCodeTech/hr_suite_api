namespace Application.DTOs
{
    public class PayslipListDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public double USD { get; set; }
        public double LBP { get; set; }
        public double Allowences { get; set; }
        public double Expenses { get; set; }
    }
}
