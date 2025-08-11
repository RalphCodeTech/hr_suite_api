using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Sys_MediaType
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Type { get; set; }
        public int MaxSize { get; set; }
        [MaxLength(10)]
        public string Extension { get; set; }
        public ICollection<RecordsAttachment> RecordsAttachments { get; set; }
    }
}
