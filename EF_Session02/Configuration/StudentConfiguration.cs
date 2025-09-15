using Microsoft.EntityFrameworkCore;
using System;
using EF_Session02;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Session02.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            #region OneToManeBetweenStudent_Department
            builder.HasOne(E => E.Department).WithMany(d => d.Students).
                HasForeignKey(E => E.Dep_Id).OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
