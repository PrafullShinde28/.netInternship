

namespace Assignment03p1
{
    internal class Program
    {
        static SbContext sb = new SbContext();

        static void Main(string[] args)
        {
            int n;
            do
            {
                Console.WriteLine("\n1->Add Student");
                Console.WriteLine("2->Update Student");
                Console.WriteLine("3->Delete Student");
                Console.WriteLine("4->Get All Students");
                Console.WriteLine("-1->Exit");

                n = Convert.ToInt32(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Age: ");
                        string age = Console.ReadLine();

                        Console.Write("Enter Course Name: ");
                        string courseName = Console.ReadLine();

                        AddStudent(name, age, courseName);
                        Console.WriteLine("Student added successfully");
                        break;

                    case 2:
                        Console.Write("Enter Student ID to update: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Name: ");
                        string newName = Console.ReadLine();

                        Console.Write("Enter New Age: ");
                        string newAge = Console.ReadLine();

                        Console.Write("Enter New Course Name: ");
                        string newCourse = Console.ReadLine();

                        UpdateStudent(id, newName, newAge, newCourse);
                        Console.WriteLine("Student updated successfully");
                        break;

                    case 3:
                        Console.Write("Enter Student ID to delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());
                        DeleteStudent(deleteId);
                        Console.WriteLine("Student deleted successfully");
                        break;

                    case 4:
                        GetAllStudents();
                        break;
                }

            } while (n != -1);
        }



        public static void AddStudent(string name, string age, string courseName)
        {
            Student student = new Student
            {
                Name = name,
                Age = age
            };

            sb.students.Add(student);
            sb.SaveChanges();

            Course course = new Course
            {
                CourseName = courseName,
                StudentId = student.StudentId
            };

            sb.courses.Add(course);
            sb.SaveChanges();
        }

        public static void UpdateStudent(int id, string name, string age, string courseName)
        {
            Student student = sb.students
                .Where(s => s.StudentId == id)
                .FirstOrDefault();

            if (student == null)
            {
                Console.WriteLine("Student not found");
                return;
            }

            student.Name = name;
            student.Age = age;

            Course course = sb.courses
                .Where(c => c.StudentId == id)
                .FirstOrDefault();

            if (course != null)
                course.CourseName = courseName;
            else
            {
                sb.courses.Add(new Course
                {
                    CourseName = courseName,
                    StudentId = id
                });
            }

            sb.SaveChanges();
        }

        public static void DeleteStudent(int id)
        {
            Student student = sb.students.Find(id);
            if (student == null)
            {
                Console.WriteLine("Student not found");
                return;
            }

            var courses = sb.courses.Where(c => c.StudentId == id).ToList();
            sb.courses.RemoveRange(courses);
            sb.students.Remove(student);

            sb.SaveChanges();
        }

        public static void GetAllStudents()
        {
            var students = sb.students
                .Select(s => new
                {
                    s.StudentId,
                    s.Name,
                    s.Age,
                    Courses = sb.courses
                                .Where(c => c.StudentId == s.StudentId)
                                .Select(c => c.CourseName)
                                .ToList()
                })
                .ToList();

            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.Name}, Age: {s.Age}");
                foreach (var c in s.Courses)
                    Console.WriteLine($"   Course: {c}");
            }
        }
    }
}
