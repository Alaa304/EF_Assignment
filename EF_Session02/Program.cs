using System;
using Microsoft.EntityFrameworkCore;

namespace EF_Session02
{
    class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();
            Topic topic1 = new Topic() { Name = "MVC" };
            Topic topic2 = new Topic() { Name = "Entity Framework Core" };
            context.Topics.AddRange(topic1, topic2);
            context.SaveChanges();

            Department department1 = new Department()
            {
                Name = "IT",
                HiringDate = DateTime.Now,
            };
            Department department2 = new Department()
            {
                Name = "Software Engineering",
                HiringDate = new DateTime(2023, 9, 1),
            };
            context.Departments.AddRange(department1, department2);
            context.SaveChanges();  // IDs للقسم اتولدت هنا

            Instructor instructor1 = new Instructor()
            {
                Name = "Alaa",
                Salary = 5000,
                HourRateBouns = 4,
                Address = "Assiut",
                Department = department1
            };
            Instructor instructor2 = new Instructor()
            {
                Name = "Sara",
                Salary = 7000,
                HourRateBouns = 6,
                Address = "Alexandria",
                Department = department2
            };
            context.Instructors.AddRange(instructor1, instructor2);
            context.SaveChanges();

            department1.HeadID = instructor1.ID;
            department2.HeadID = instructor2.ID;
            context.SaveChanges();

            Course course1 = new Course()
            {
                Name = "EF Core",
                Duration = 80,
                Description = "Learn EF Core from scratch",
                Top_ID = topic1.ID
            };
            Course course2 = new Course()
            {
                Name = "ASP.NET Core",
                Duration = 100,
                Description = "Master ASP.NET Core Web Development",
                Top_ID = topic2.ID
            };
            context.Courses.AddRange(course1, course2);
            context.SaveChanges();

            Student student1 = new Student()
            {
                FName = "Mohamed",
                LName = "Ali",
                Address = "Cairo",
                Age = 22,
                Department = department1
            };
            Student student2 = new Student()
            {
                FName = "Hassan",
                LName = "Omar",
                Address = "Giza",
                Age = 21,

            }; var topic = new Topic { Name = "ASP.NET" };
            context.Topics.Add(topic);
                context.SaveChanges();
                Console.WriteLine("Topic Added!");

                var topics = context.Topics.ToList();
                Console.WriteLine("All Topics:");
            foreach (var t in topics)
                Console.WriteLine($"{t.ID} - {t.Name}");

            var topicToUpdate = context.Topics.FirstOrDefault();
            if (topicToUpdate != null)
            {
                topicToUpdate.Name = "ASP.NET Updated";
                context.SaveChanges();
                Console.WriteLine("Topic Updated!");
            }

            var topicToDelete = context.Topics.FirstOrDefault();
            if (topicToDelete != null)
            {
                context.Topics.Remove(topicToDelete);
                context.SaveChanges();
                Console.WriteLine("Topic Deleted!");
            }
        }
    } }