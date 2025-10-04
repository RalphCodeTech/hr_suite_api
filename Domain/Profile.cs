using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Profile
    {
        [Key]
        public int Id { get; set; }
        public required string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string MobileNumber { get; set; }
        public required string UserName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? Position { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int? ManagerId { get; set; }
        public Profile? Manager { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal LeaveBalance { get; set; }
        [Column(TypeName = "decimal(4,2)")]
        public decimal SickBalance { get; set; }
        public DateTime ContractStartDate { get; set; }
        public DateTime? ContractTerminationDate { get; set; }
        public bool IsHeadOfDepartment { get; set; }
        public DateTime CreateDate { get; set; }
        public double AllowedLeave { get; set; }
        public double SalaryUSD { get; set; }
        public bool IsActive { get; set; }
    }
}
