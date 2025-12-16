using Assignment04.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment04.Controllers
{
    
    public class StudentController : Controller
    {
        StudentContext sb = new StudentContext();
        public IActionResult Index()
        {
            List<Student> students = sb.students.Include(s=>s.courses).ToList();
            return View(students);
        }
        public IActionResult Create() 
        {
            return View();
        }
        public IActionResult AfterCreate(Student student, string courseName)
        {
            Course course = new Course
            {
              
                CourseName = courseName
            };

            student.courses.Add(course);

            sb.students.Add(student);
            sb.SaveChanges();

            return RedirectToAction("Index");

        }


        public IActionResult Edit(int id)
        {
            Student s1 = sb.students
                  .Include(s => s.courses)
                  .FirstOrDefault(s => s.StudentId == id);

            return View(s1);

        }
        public IActionResult AfterEdit(Student student,string courseName) 
        {
            Student s1 = sb.students
                  .Include(s => s.courses)
                  .FirstOrDefault(s => s.StudentId == student.StudentId);

            s1.StudName = student.StudName;
            s1.Age = student.Age;

            var course = s1.courses.FirstOrDefault();
            if (course != null)
            {
                course.CourseName = courseName;
            }

            sb.SaveChanges(); 

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) 
        {
            var student = sb.students
                        .Include(s => s.courses)
                        .FirstOrDefault(s => s.StudentId == id);

            sb.students.Remove(student);
            sb.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
