using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Feed
    {
        [Key]
        public int Id { get; set; }
        public string Text { get; set; }
        public int ProfileId { get; set; }
        public Profile Profile { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int LikeCount { get; set; } = 0;
    }
}
