using c_entities03.Data;
using c_entities03.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Operations
{
    public class UpdateOperations
    {
        private readonly AppDbContext db;

        public UpdateOperations(AppDbContext context)
        {
            db = context;
        }

        // 1. Change Course Price
        public void ChangePrice(int courseId, decimal newPrice)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (newPrice < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }

            course.Price = newPrice;

            db.SaveChanges();

            Console.WriteLine("Course price updated successfully.");
        }

        // 2. Update Enrollment Progress
        public void UpdateProgress(int studentId, int courseId, decimal progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100.");
                return;
            }

            var enrollment = db.Enrollments
                .Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            enrollment.Progress = progress;

            if (progress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
            else if (enrollment.Status == EnrollmentStatus.Completed)
            {
                enrollment.Status = EnrollmentStatus.Active;
            }

            db.SaveChanges();

            Console.WriteLine("Progress updated successfully.");
        }

        // 3. Publish Course
        public void PublishCourse(int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (course.IsPublished)
            {
                Console.WriteLine("Course is already published.");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            db.SaveChanges();

            Console.WriteLine("Course published successfully.");
        }
    }
}
