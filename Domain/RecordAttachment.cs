using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class RecordsAttachment
    {
        [Key]
        public int Id { get; set; }
        public string FileURL { get; set; }
        [MaxLength(500)]
        public string FileName { get; set; }
        [MaxLength(500)]
        public string FilePath { get; set; }
        [MaxLength(250)]
        public string? HyperlinkURL { get; set; }
        [MaxLength(10)]
        public string? Language { get; set; }
        [MaxLength(500)]
        public string? ThumbnailURL { get; set; }
        public Sys_AttachmentType? AttachmentType { get; set; }
        public string AttachmentTypeId { get; set; }
        public Sys_MediaType? MediaType { get; set; }
        public int? MediaTypeId { get; set; }
        public int RecordId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? CreateBy { get; set; }
        public string? UpdateBy { get; set; }
        public string? DocumentName { get; set; }
    }
}
