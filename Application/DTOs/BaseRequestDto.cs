using Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.DTOs
{

    public abstract class BaseRequestDto
    {
        public int Id { get; set; }
        public string? RequestName { get; set; }
        public DateTime FromDate { get; set; }
        public bool? IsFromAM { get; set; }
        public DateTime ToDate { get; set; }
        public bool? IsToAM { get; set; }
        public string ManagerStatus { get; set; }
        public string HrStatus { get; set; }
        public DateTime CreatedDate { get; set; }

    }
    public class MyRequestsDto : BaseRequestDto
    {
        public string Manager { get; set; }
        public decimal TotalDays { get; set; }

    }


    public class TeamRequestsDto : BaseRequestDto
    {
        public string Requestor { get; set; }
        public decimal TotalDays { get; set; }

    }


    public class RequestDetailsDto : BaseRequestDto
    {
        public string Requestor { get; set; }
        public string? Manager { get; set; }
        public DateTime RequestDate { get; set; }
        public decimal TotalDays { get; set; }
        public DateTime? HrResponseDate { get; set; }
        public DateTime? ManagerResponseDate { get; set; }
        public string? Notes { get; set; }
        public string? ManagerNotes { get; set; }
        public string? HrNotes { get; set; }
        public string DocumentUrl { get; set; }
    }

    public class RequestDetailsPortalDto : RequestDetailsDto
    {
        public string RequestorEmail { get; set; }
    }
}
