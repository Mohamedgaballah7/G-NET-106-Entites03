using c_entities03.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Operations
{
    public class DeleteOperations
    {
        private readonly AppDbContext db;

        public DeleteOperations(AppDbContext context)
        {
            db = context;
        }

        public void UnenrollStudent(int studentId, int courseId)
        {
            var enrollment = db.Enrollments
                .Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            Console.WriteLine("Student unenrolled successfully.");
        }

        public void TryDeleteCategory(int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            db.Categories.Remove(category);

            try
            {
                db.SaveChanges();
                Console.WriteLine("Category deleted.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Cannot delete category.");
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public void SafeDeleteCategory(int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            bool hasSubCategories = db.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            if (hasSubCategories)
            {
                Console.WriteLine("Cannot delete: Category has sub-categories.");
                return;
            }

            bool hasCourses = db.Courses
                .Any(c => c.CategoryId == categoryId);

            if (hasCourses)
            {
                Console.WriteLine("Cannot delete: Category has courses.");
                return;
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            Console.WriteLine("Category deleted successfully.");
        }

        public void DeleteCourse(int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            int beforeCount = db.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine($"Enrollments Before Delete: {beforeCount}");

            db.Courses.Remove(course);
            db.SaveChanges();

            int afterCount = db.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine($"Enrollments After Delete: {afterCount}");

          
            Console.WriteLine("Course deleted successfully.");
        }
    }
}
