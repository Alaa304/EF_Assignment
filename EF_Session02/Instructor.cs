using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    public class Instructor
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }
        [StringLength(150)]
        public string Address { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal HourRateBouns { get; set; }
       // public int Dept_ID { get; set; }
    }
}
