using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    public class Topic
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public int CourseId { get; set; }
        [InverseProperty(nameof(Course.Topic))]
        public Course Course { get; set; }
    }
}
