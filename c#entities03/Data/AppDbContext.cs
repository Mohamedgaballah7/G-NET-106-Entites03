using c_entities03.Configurations;
using c_entities03.Entities;
using c_entities03.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=OnlineLearningDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Instructor>().HasData(
                new Instructor
                {
                    Id = 1,
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed@example.com",
                    Bio = "C# and .NET Instructor",
                    JoinedAt = new DateTime(2025, 1, 1)
                },
                new Instructor
                {
                    Id = 2,
                    FullName = "Omar Ali",
                    Email = "omar@example.com",
                    Bio = "Programming Instructor",
                    JoinedAt = new DateTime(2025, 2, 1)
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming" },
                new Category { Id = 2, Name = "Backend", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Frontend" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "C# Basics",
                    Description = "Learn C# Fundamentals",
                    Price = 500,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = new DateTime(2025, 3, 1),
                    InstructorId = 1,
                    CategoryId = 1
                },
                new Course
                {
                    Id = 2,
                    Title = "ASP.NET Core",
                    Description = "Learn Web API",
                    Price = 1000,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedDate = new DateTime(2025, 4, 1),
                    InstructorId = 2,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 3,
                    Title = "Advanced C#",
                    Description = "Advanced C# Concepts",
                    Price = 1500,
                    Level = CourseLevel.Advanced,
                    IsPublished = false,
                    PublishedDate = null,
                    InstructorId = 1,
                    CategoryId = 2
                }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FullName = "Mohamed Samy",
                    Email = "mohamed@example.com",
                    DateOfBirth = new DateTime(2002, 2, 10)
                },
                new Student
                {
                    Id = 2,
                    FullName = "Ali Hassan",
                    Email = "ali@example.com",
                    DateOfBirth = new DateTime(2003, 5, 15)
                },
                new Student
                {
                    Id = 3,
                    FullName = "Mahmoud Ahmed",
                    Email = "mahmoud@example.com",
                    DateOfBirth = new DateTime(2001, 8, 20)
                }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    StudentId = 1,
                    CourseId = 1,
                    EnrollmentDate = new DateTime(2025, 5, 1),
                    Progress = 50,
                    Status = EnrollmentStatus.Active,
                    FinalGrade = null
                },
                new Enrollment
                {
                    StudentId = 2,
                    CourseId = 1,
                    EnrollmentDate = new DateTime(2025, 5, 2),
                    Progress = 100,
                    Status = EnrollmentStatus.Completed,
                    FinalGrade = 95
                },
                new Enrollment
                {
                    StudentId = 3,
                    CourseId = 2,
                    EnrollmentDate = new DateTime(2025, 5, 3),
                    Progress = 30,
                    Status = EnrollmentStatus.Active,
                    FinalGrade = null
                }
            );

            modelBuilder.ApplyConfiguration(new InstructorConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new EnrollmentConfiguration());
        }
    }
}
