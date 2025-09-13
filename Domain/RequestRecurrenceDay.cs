using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class RequestRecurrenceDay
    {
        [Key]
        public int Id { get; set; }
        public int Day { get; set; }
        public int RequestId { get; set; }
        public Request Request { get; set; }
    }
}
