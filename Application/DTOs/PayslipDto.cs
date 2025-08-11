namespace Application.DTOs
{
    public class PayslipDto
    {
        public double Transportation { get; set; }
        public double ExpenseLivingConditions { get; set; }
        public double FamilyAllownces { get; set; }
        public double IncomeTax { get; set; }
        public double NSSF { get; set; }
        public double SalaryLBP { get; set; }
        public double SalaryUSD { get; set; }
        public DateOnly Date { get; set; }
    }
}
