using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    [Table("Courses")]
    public class Course
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(255)]
        public string Description { get; set; }
        public int Top_ID { get; set; }
        [InverseProperty(nameof(Topic.Course))]
        public virtual Topic Topic { get; set; }

        [InverseProperty(nameof(Stud_Course.Course))]
        public virtual ICollection<Stud_Course> StudenCourss { set; get; } = new HashSet<Stud_Course>();
        [InverseProperty(nameof(Course_Inst.Course))]
        public virtual ICollection<Course_Inst> Course_Insts { set; get; } = new HashSet<Course_Inst>();

    }
}
