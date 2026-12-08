using c_entities03.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Operations
{
    public class ReadOperations
    {
        private readonly AppDbContext db;

        public ReadOperations(AppDbContext context)
        {
            db = context;
        }

        // 1. Find Course by ID and Title
        public void FindCourse()
        {
            var courseById = db.Courses.Find(1);

            if (courseById == null)
                Console.WriteLine("Course not found by ID.");
            else
                Console.WriteLine($"Found by ID: {courseById.Title}");

            var courseByTitle = db.Courses
                .FirstOrDefault(c => c.Title == "C# Basics");

            if (courseByTitle == null)
                Console.WriteLine("Course not found by Title.");
            else
                Console.WriteLine($"Found by Title: {courseByTitle.Title}");
        }

        // 2. Filter Courses by Price
        public void FilterCourses(decimal minPrice, decimal maxPrice)
        {
            var courses = db.Courses
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new
                {
                    c.Title,
                    c.Level,
                    c.Price
                })
                .ToList();

            if (!courses.Any())
            {
                Console.WriteLine("No courses found.");
                return;
            }

            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"{course.Title} | {course.Level} | {course.Price}");
            }
        }

        // 3. Sub-Categories and Top-Level Categories
        public void PrintCategories(int categoryId)
        {
            var subCategories = db.Categories
                .Where(c => c.ParentCategoryId == categoryId)
                .ToList();

            Console.WriteLine("Sub-Categories:");

            if (!subCategories.Any())
                Console.WriteLine("No sub-categories found.");

            foreach (var category in subCategories)
            {
                Console.WriteLine(category.Name);
            }

            var topCategories = db.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("Top-Level Categories:");

            foreach (var category in topCategories)
            {
                Console.WriteLine(category.Name);
            }
        }

        // 4. Course Roster
        public void CourseRoster(int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            var studentIds = db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            Console.WriteLine($"Total Enrolled Students: {studentIds.Count}");

            var students = db.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            foreach (var student in students)
            {
                Console.WriteLine(student.FullName);
            }
        }
    }
}
