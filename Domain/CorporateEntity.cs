using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CorporateEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public int WfhPerWeek { get; set; }
        public double ExchangeRate { get; set; }
        //public ICollection<AppUser> Employees { get; set; }
    }
}
