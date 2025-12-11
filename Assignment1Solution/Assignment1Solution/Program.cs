namespace Assignment1Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the number of students : ");
            int n = Console.ReadLine
            for (int i = 0; i < n; i++) {
                Console.WriteLine("Enter student information: ");
                Console.WriteLine("Enter student name");
                string name = Console.ReadLine();
                Console.WriteLine("Enter student roll no ");
                int rollNO = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter student age");
                int age = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter student course");
                string course = Console.ReadLine();

                student stud1 = new student(name, rollNO, age, course);
                stud1.dispaly();
            }
            
           

        }
    }
    class student
    {
        private string _studentName;
        private int _rollNo;
        private int _age;
        private string _course;
        public student(string _studentName, int _rollNo, int _age, string _course)
        {
            this._studentName = _studentName;
            this._rollNo = _rollNo;
            this._age = _age;
            this._course = _course;

        }
        public void dispaly()
        {
            Console.WriteLine($"Student Name :{_studentName} Roll No :{_rollNo} Course : {_course}  age : {_age}");
        }
    }
}
