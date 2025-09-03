using Route_CSharp_EFCore_S2.Contexts;
using Route_CSharp_EFCore_S2.Models;
using System;

namespace Route_CSharp_EFCore_S2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ItiContext();

            // 1- Add Department
            var dept = new Department { Dept_Name = "CS", Location = "Cairo", HiringDate = DateTime.Now };
            context.Departments.Add(dept);
            context.SaveChanges();

            // 2- Add Topic 
            var topic = new Topic
            {
                Top_Name = "Programming Basics"
            };
            context.Topics.Add(topic);
            context.SaveChanges();

            // 3- Add Student
            var student = new Student { FName = "Ahmed", LName = "Ali", Age = 27, Address = "Cairo", Dept_Id = dept.Dept_Id };
            context.Students.Add(student);
            context.SaveChanges();

            // 4- Add Course
            var course = new Course { Crs_Name = "C#", Description = "Intro", Duration = 30, Dept_Id = dept.Dept_Id , Top_Id=topic.Top_Id};
            context.Courses.Add(course);
            context.SaveChanges();

            // 5- Add Instructor
            var instructor = new Instructor { Name = "Dr. Mohamed", Salary = 10000, Bonus = 2000, HourRate = 150, Address = "Alex", Dept_Id = dept.Dept_Id };
            context.Instructors.Add(instructor);
            context.SaveChanges();

            // 6- Assign Instructor to Course
            var courseInst = new Course_Inst { Crs_Id = course.Crs_Id, Ins_Id = instructor.Ins_Id, Evaluation = "Excellent" };
            context.Course_Insts.Add(courseInst);
            context.SaveChanges();

            // 7- Update Student
            student.Address = "Giza";
            context.Students.Update(student);
            context.SaveChanges();

            // 8- Delete Student
            context.Students.Remove(student);
            context.SaveChanges();

            Console.WriteLine("=== Done ===");
        }
    }
}
