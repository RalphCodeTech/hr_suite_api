using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class SalaryStatement
    {
        [Key]
        public int Id { get; set; }
        public required string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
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
