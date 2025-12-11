using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using static System.Formats.Asn1.AsnWriter;

namespace Assignment02SolutionPart2
{
    internal class Program
    {
        static void Main(string[] args)
        {   //5.Given a list of integers: { 10, 2, 30, 4, 55, 60, 7, 8 }
            
            int[] arr = { 10, 2, 30, 4, 55, 60, 7, 8 };
            List<int> list1 = new List<int>();
            foreach (var item in arr)
            {
                list1.Add(item);
            }
            //a.Find all even numbers using LINQ.
            var result = from list in list1
                         where list%2==0
                         select list;
            Console.WriteLine("result after {Find all even numbers using LINQ.} ");
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            

            // b. Find max, min, average
            var maxValue = list1.Max();
            var minValue = list1.Min();
            var avgValue = list1.Average();

            Console.WriteLine("Maximum value = " + maxValue);
            Console.WriteLine("Minimum value = " + minValue);
            Console.WriteLine("Average value = " + avgValue);

            var sortedAsc = list1.OrderBy(x => x);        // ascending
            var sortedDesc = list1.OrderByDescending(x => x); // descending

            Console.WriteLine("Sorted Ascending:");
            foreach (var item in sortedAsc)
                Console.WriteLine(item);

            Console.WriteLine("Sorted Descending:");
            foreach (var item in sortedDesc)
                Console.WriteLine(item);

            //c.Display numbers greater than 20 sorted descending.
            Console.WriteLine("Sorted Descending:");
            var sorteddesc = list1.OrderByDescending(x => x);
            foreach (var item in sortedDesc)
            {
                Console.WriteLine(item);
            }

            //Part B:
            //LINQ
            //6. Create a list of Employees (Id, Name, Dept, Salary).
            List<employee> listemp = new List<employee>(){
                 new employee{Id=1,Name="prafull",Dept="cse",Salary=200000},
                 new employee{Id=2,Name="adoph hitler",Dept="painter",Salary=50000000},
                 new employee{Id=3,Name="mao zedong",Dept="newspaper distributor",Salary=5000},
                 new employee{Id=4,Name="putin",Dept="spy",Salary=200000000},
                 new employee{Id=5,Name="bharat kadam",Dept="IT",Salary=250000},
                 new employee{Id=6,Name="vishwdeep kop samarthak",Dept="IT",Salary=200000}
                };

            //Using LINQ:
            //a.Print names of employees from 'IT' department.
            var result3 = from employee in listemp
                          where employee.Dept == "IT"
                          select employee;
            Console.WriteLine("Employees from IT Department:");
            foreach (var emp in result3)
            {
                Console.WriteLine(emp.Name);
            }
            //b. Find employee with highest salary.
            var result4 = listemp.Max(a=>a.Salary);
            Console.WriteLine($"Employees wih highest salary: {result4}");
            //c. Group employees by department.
            var result5 = from emp in listemp
                          group emp by emp.Dept into g
                          select new
                          {
                              Department = g.Key,
                              Employees = g
                          };

            foreach (var group in result5)
            {
                Console.WriteLine("Department: " + group.Department);

                foreach (var emp in group.Employees)
                {
                    Console.WriteLine("  " + emp.Name);
                }
            }

            List<student> students = new List<student>() {
            new student { Id = 1, Name = "Rohan" },
             new student { Id = 2, Name = "Priya" }
                };

            List<mark> marks = new List<mark>() {
              new mark { Id = 1, Sub = "Math", Score = 90 },
              new mark { Id = 1, Sub = "Science", Score = 85 },
             new mark { Id = 2, Sub = "Math", Score = 95 }
            };

            // 7. Join two lists
            var result6 = from s in students      // List1
                          join m in marks         // List2
                          on s.Id equals m.Id
                          select new
                          {
                              StudentName = s.Name,
                              Subject = m.Sub,
                              Score = m.Score
                          };

            foreach (var item in result6)
            {
                Console.WriteLine($"{item.StudentName} - {item.Subject} - {item.Score}");
            }


        }
        class employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Dept { get; set; }
            public int Salary { get; set; }
        }
        class student
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
        class mark
        {
            public int Id { get; set; }
            public string Sub { get; set; }
            public int Score { get; set; }
        }
    }
}
//Part B:
//LINQ
//5.Given a list of integers: { 10, 2, 30, 4, 55, 60, 7, 8 }
//a.Find all even numbers using LINQ.
//b.Find max, min, average.
//c.Display numbers greater than 20 sorted descending.

//6. Create a list of Employees (Id, Name, Dept, Salary).
//Using LINQ:
//a.Print names of employees from 'IT' department.
//b. Find employee with highest salary.
//c. Group employees by department.

//7. Using LINQ, join two lists:List1: Student(Id, Name)List2: Marks(StudentId, Subject, Score)