using c_entities03.Data;
using c_entities03.Operations;

namespace c_entities03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDbContext();

            var create = new CreateOperations(db);
            var read = new ReadOperations(db);
            var update = new UpdateOperations(db);
            var delete = new DeleteOperations(db);

            // ================= CREATE =================

            Console.WriteLine("\n========== CREATE ==========");

            // 1. Add Instructor
            int instructorId = create.AddInstructor();

            // 2. Add Course
            // Category 4 is Frontend from seed data.
            int newCourseId = create.AddCourse(instructorId, 4);

            // 3. Add Several Students
            var studentIds = create.AddStudents();

            // 4. Enroll Student
            // Course 1 is already published in seed data.
            if (studentIds.Count > 0)
            {
                create.EnrollStudent(studentIds[0], 1);
            }

            // ================= READ =================

            Console.WriteLine("\n========== READ ==========");

            // 1. Find Course
            read.FindCourse();

            // 2. Filter Courses
            read.FilterCourses(400, 1500);

            // 3. Sub-Categories
            read.PrintCategories(1);

            // 4. Course Roster
            read.CourseRoster(1);

            // ================= UPDATE =================

            Console.WriteLine("\n========== UPDATE ==========");

            // 1. Change Price
            update.ChangePrice(1, 700);

            // 2. Update Progress
            if (studentIds.Count > 0)
            {
                update.UpdateProgress(studentIds[0], 1, 100);
            }

            // 3. Publish Course
            update.PublishCourse(3);

            // ================= DELETE =================

            Console.WriteLine("\n========== DELETE ==========");

            // 1. Unenroll Student
            if (studentIds.Count > 0)
            {
                delete.UnenrollStudent(studentIds[0], 1);
            }

            // 2. Try deleting a category with sub-categories
            delete.TryDeleteCategory(1);

            // 3. Safe Category Delete
            // Category 5 must be an empty seeded category.
            delete.SafeDeleteCategory(5);

            // 4. Delete Course with Enrollments
            delete.DeleteCourse(1);

            Console.WriteLine("\n========== FINISHED ==========");
        }
    }
}
