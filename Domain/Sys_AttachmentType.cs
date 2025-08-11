using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Sys_AttachmentType
    {
        [Key]
        [MaxLength(100)]
        public string Type { get; set; }
        [MaxLength(100)]
        public string? Dimensions { get; set; }
        [MaxLength(100)]
        public string? ThumbnailDimensions { get; set; }
        public ICollection<RecordsAttachment> RecordsAttachments { get; set; }
    }
}
