using c_entities03.Data;
using c_entities03.Entities;
using c_entities03.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities03.Operations
{
    public class CreateOperations
    {
        private readonly AppDbContext db;

        public CreateOperations(AppDbContext context)
        {
            db = context;
        }

        // 1. Add Instructor
        public int AddInstructor()
        {
            var instructor = new Instructor
            {
                FullName = "Mostafa Ibrahim",
                Email = "mostafa@example.com",
                Bio = "Software Engineering Instructor",
                JoinedAt = DateTime.Now
            };

            db.Instructors.Add(instructor);
            db.SaveChanges();

            Console.WriteLine($"Instructor Added. ID: {instructor.Id}");

            return instructor.Id;
        }

        // 2. Add Course
        public int AddCourse(int instructorId, int categoryId)
        {
            var instructor = db.Instructors.Find(instructorId);
            var category = db.Categories.Find(categoryId);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                return 0;
            }

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return 0;
            }

            var course = new Course
            {
                Title = "Entity Framework Core",
                Description = "Learn EF Core",
                Price = 800,
                Level = CourseLevel.Intermediate,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            db.Courses.Add(course);
            db.SaveChanges();

            Console.WriteLine($"Course Added. ID: {course.Id}");

            return course.Id;
        }

        // 3. Add Several Students
        public List<int> AddStudents()
        {
            var students = new List<Student>
            {
                new Student
                {
                    FullName = "Student One",
                    Email = "student1@example.com",
                    DateOfBirth = new DateTime(2002, 1, 1)
                },
                new Student
                {
                    FullName = "Student Two",
                    Email = "student2@example.com",
                    DateOfBirth = new DateTime(2003, 2, 2)
                },
                new Student
                {
                    FullName = "Student Three",
                    Email = "student3@example.com",
                    DateOfBirth = new DateTime(2004, 3, 3)
                }
            };

            db.Students.AddRange(students);
            db.SaveChanges();

            foreach (var student in students)
            {
                Console.WriteLine($"{student.FullName} - ID: {student.Id}");
            }

            return students.Select(s => s.Id).ToList();
        }

        // 4. Enroll Student
        public void EnrollStudent(int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);
            var course = db.Courses.Find(courseId);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine("Enrollment refused: Course is not published.");
                return;
            }

            var existingEnrollment = db.Enrollments.Find(studentId, courseId);

            if (existingEnrollment != null)
            {
                Console.WriteLine("Student is already enrolled in this course.");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            };

            db.Enrollments.Add(enrollment);
            db.SaveChanges();

            Console.WriteLine("Student enrolled successfully.");
        }
    }
}
