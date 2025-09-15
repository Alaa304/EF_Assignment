using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

        [Required]
        [DataType(DataType.Date)]
        public DateTime HiringDate { get; set; }

        // Navigation Property (One to Many)
        [InverseProperty(nameof(Student.Department))]

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        [InverseProperty(nameof(Instructor.Department))]
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

        public int HeadID { get; set; }
        [InverseProperty(nameof(Instructor.HeadOfDepartment))]
        public Instructor Head { get; set; }=null!;
    }

}
