using EF_Core_1.Models;
using EF_Core_3.Contexts;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            using ITIDbContext db = new ITIDbContext();

            var departments = new Department
            {
                Name = "IT",
            };

            db.Departments.Add(departments);
            db.SaveChanges();

            var manager = new Instructor
            {
                Name = "Alyaa",
                Dept_ID = departments.ID
            };

            db.Instructors.Add(manager);
            db.SaveChanges();


            //Update Department with ManagerId
            departments.ManagerId = manager.ID;
            db.Departments.Update(departments);
            db.SaveChanges();

            var students = new Student
            {
                FName = "Soher",
                Dept_ID = departments.ID
            };

            db.Students.Add(students);
            db.SaveChanges();

            var topic = new Topic
            {
                Name = "Programming"
            };

            db.Topics.Add(topic);
            db.SaveChanges();

            var courses = new Course
            {
                Name = "C# Basics",
                Top_ID = topic.ID
            };

            db.Courses.Add(courses);
            db.SaveChanges();

            var studCourse = new StudCourse
            {
                Stud_ID = students.ID,
                Course_ID = courses.ID,
                Grade = 95
            };

            db.StudCourses.Add(studCourse);
            db.SaveChanges();

            var courseInst = new CourseInst
            {
                Inst_ID = manager.ID,
                Course_ID = courses.ID,
                Evaluate = "Excellent"
            };

            db.CourseInsts.Add(courseInst);
            db.SaveChanges();

            Console.WriteLine("All Data Inserted Successfully!");

            var allstudents = db.Students.ToList();
            foreach (var s in allstudents)
            {
                Console.WriteLine($"{s.ID} - {s.FName}");
            }
            #endregion

            #region 2
            // INSERT 
            var department = new Department { Name = "CS" };
            db.Departments.Add(department);
            db.SaveChanges();

            var manager2 = new Instructor { Name = "Omar", Dept_ID = department.ID };
            db.Instructors.Add(manager2);
            db.SaveChanges();

            department.ManagerId = manager2.ID;
            db.Departments.Update(department);
            db.SaveChanges();

            var student = new Student { FName = "Engy", Dept_ID = department.ID };
            db.Students.Add(student);
            db.SaveChanges();

            var topic2 = new Topic { Name = "LinQ" };
            db.Topics.Add(topic2);
            db.SaveChanges();

            var course = new Course { Name = "SQL Basics", Top_ID = topic.ID };
            db.Courses.Add(course);
            db.SaveChanges();

            var studCourse2 = new StudCourse
            {
                Stud_ID = student.ID,
                Course_ID = course.ID,
                Grade = 88
            };
            db.StudCourses.Add(studCourse2);
            db.SaveChanges();

            var courseInst2 = new CourseInst
            {
                Inst_ID = manager2.ID,
                Course_ID = course.ID,
                Evaluate = "Very Good"
            };
            db.CourseInsts.Add(courseInst2);
            db.SaveChanges();

            Console.WriteLine("Insert Done!");


            //SELECT 

            var allStudents = db.Students.ToList();

            Console.WriteLine("All Students:");
            foreach (var s in allStudents)
                Console.WriteLine($"{s.ID} - {s.FName}");


            // UPDATE 

            var stud = db.Students.FirstOrDefault();
            if (stud != null)
            {
                stud.FName = "Alyaa tamer";
                db.SaveChanges();
                Console.WriteLine("Student Updated!");
            }


            //EAGER LOADING 

            var studentWithCourses = db.Students
                .Where(s => s.ID == 1)
                .Include(s => s.StudCourses)
                .ThenInclude(sc => sc.Course)
                .FirstOrDefault();

            if (studentWithCourses != null)
            {
                Console.WriteLine($"Student: {studentWithCourses.FName}");
                foreach (var sc in studentWithCourses.StudCourses)
                    Console.WriteLine($"Course: {sc.Course.Name} - Grade: {sc.Grade}");
            }


            //LAZY LOADING 

            var allstud = db.Students.FirstOrDefault();
            if (allstud != null)
            {
                Console.WriteLine($"Student: {allstud.FName}");
                foreach (var sc in student.StudCourses)
                    Console.WriteLine($"Course: {sc.Course.Name} - Grade: {sc.Grade}");
            }

            // DELETE

            var all = db.Students.FirstOrDefault();
            if (all != null)
            {
                db.Students.Remove(all);
                db.SaveChanges();
                Console.WriteLine("Student Deleted!");
            } 
            #endregion

        }
    }
}
