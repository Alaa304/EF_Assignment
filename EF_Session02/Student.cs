using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    public class Student
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [StringLength(50)]
        public string FName { get; set; }
        [Required]
        [StringLength(50)]
        public string LName { get; set; }
          [StringLength(50)]

        public string Address { get; set; }
        [Required]
        [Range(18,60)]
        public int Age { get; set; }
        public int Dep_Id { get; set; }
        [InverseProperty(nameof(Department.Students))]
        public Department Department { get; set; }
        [InverseProperty(nameof(Stud_Course.Student))]
        public ICollection<Stud_Course> StudenCourss { set; get; } = new HashSet<Stud_Course>();

    }
}
