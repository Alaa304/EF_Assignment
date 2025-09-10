using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session02
{
    internal class AppDbContext: DbContext
    {
        public AppDbContext() { }

        public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Topic> Topics { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 👇 هنا بتحدد Provider بتاع SQL Server
                optionsBuilder.UseSqlServer("Server=.;Database=EF_Session02DB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             modelBuilder.Entity<Department>().Property(d => d.HiringDate).HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Instructor>().Property(i => i.Salary).HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Instructor>()
                .Property(i => i.HourRateBouns)
                .HasColumnType("decimal(10,2)");
        }

    }
}
