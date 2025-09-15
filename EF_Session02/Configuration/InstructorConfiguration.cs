using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02.Configuration
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasOne(i => i.Department)
                   .WithMany(d => d.Instructors)
                   .HasForeignKey(i => i.Dept_ID)
                   .OnDelete(DeleteBehavior.NoAction);


            //******************************

            builder.HasOne(i => i.HeadOfDepartment)
           .WithOne(d => d.Head)
           .HasForeignKey<Department>(d => d.HeadID)
           .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
