using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Request
    {
        [Key]
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public Profile Profile { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        [Column(TypeName = "decimal(3,1)")]
        public decimal TotalDays { get; set; }
        public int WeekNumber { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public int ManagerStatusId { get; set; }
        public Sys_Status ManagerStatus { get; set; }
        public int HrStatusId { get; set; }
        public Sys_Status HrStatus { get; set; }
        public DateTime HrResponseDate { get; set; }
        public DateTime ManagerResponseDate { get; set; }
        public string? Notes { get; set; }
        public int RequestTypeId { get; set; }
        public Sys_RequestType RequestType { get; set; }
        public bool IsFromHalfDay { get; set; }
        public bool IsToHalfDay { get; set; }
    }
}
