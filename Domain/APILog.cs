
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class APILog
    {
        [Key]
        public int Id { get; set; }
        public DateTime? Request_Timestamp { get; set; }
        public string? Request_Method { get; set; }
        public string? Request_URL { get; set; }
        public string? Request_Body { get; set; }
        public string? Response_Status { get; set; }
        public string? Response_Body { get; set; }
        public string? Response_Time { get; set; }
        public string? User_Id { get; set; }
        public string? Caller_IPAddress { get; set; }
        public string? Error_Message { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Modified_At { get; set; }
    }
}
