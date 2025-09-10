using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    public class Department
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        //public int? Ins_ID { get; set; } 
        [Required]
        [DataType(DataType.Date)]
        public DateTime HiringDate { get; set; }
    }
}
