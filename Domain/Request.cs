using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public int ManagerStatusId { get; set; }
        public Sys_Status ManagerStatus { get; set; }
        public int HrStatusId { get; set; }
        public Sys_Status HrStatus { get; set; }
        public DateTime? HrResponseDate { get; set; }
        public DateTime? ManagerResponseDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
        public string? ManagerNotes { get; set; }
        public string? HrNotes { get; set; }
        public int RequestTypeId { get; set; }
        public Sys_RequestType RequestType { get; set; }
        public bool IsFromHalfDay { get; set; }
        public bool? IsFromAM { get; set; }
        public bool IsToHalfDay { get; set; }
        public bool? IsToAM { get; set; }
        public bool IsRecurrent { get; set; }
        public ICollection<RequestRecurrenceDay> RequestRecurrenceDays { get; set; }

    }
}
