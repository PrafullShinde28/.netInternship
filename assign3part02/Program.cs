using Microsoft.EntityFrameworkCore;

namespace assign3part02
{
    internal class Program
    {
        static TaskContext db = new TaskContext();

        static void Main()
        {
            db.Database.EnsureCreated();

            int choice;
            do
            {
                Console.WriteLine("\n--- Task Management System ---");
                Console.WriteLine("1. Add Manager");
                Console.WriteLine("2. Add Staff");
                Console.WriteLine("3. Add Task");
                Console.WriteLine("4. View All Data");
                Console.WriteLine("5. Update Task Status");
                Console.WriteLine("6. Delete Task");
                Console.WriteLine("7. Exit");
                Console.Write("Enter choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1: AddManager(); break;
                    case 2: AddStaff(); break;
                    case 3: AddTask(); break;
                    case 4: ViewAll(); break;
                    case 5: UpdateTask(); break;
                    case 6: DeleteTask(); break;
                }

            } while (choice != 7);
        }

        
        static void AddManager()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();

            db.Managers.Add(new Manager { Name = name, Email = email });
            db.SaveChanges();
            Console.WriteLine("Manager added successfully.");
        }

      
        static void AddStaff()
        {
            Console.Write("Staff Name: ");
            string name = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Manager ID: ");
            int mid = Convert.ToInt32(Console.ReadLine());

            db.Staffs.Add(new Staff
            {
                Name = name,
                Email = email,
                ManagerId = mid
            });
            db.SaveChanges();
            Console.WriteLine("Staff added successfully.");
        }

        
        static void AddTask()
        {
            Console.Write("Task Title: ");
            string title = Console.ReadLine();
            Console.Write("Description: ");
            string desc = Console.ReadLine();
            Console.Write("Staff ID: ");
            int sid = Convert.ToInt32(Console.ReadLine());

            db.TaskItems.Add(new TaskItem
            {
                Title = title,
                Description = desc,
                IsCompleted = false,
                StaffId = sid
            });
            db.SaveChanges();
            Console.WriteLine("Task added successfully.");
        }

        
        static void ViewAll()
        {
            var managers = db.Managers
                .Include(m => m.Staffs)
                .ThenInclude(s => s.Tasks)
                .ToList();

            foreach (var m in managers)
            {
                Console.WriteLine($"\nManager: {m.Name} ({m.Email})");

                foreach (var s in m.Staffs)
                {
                    Console.WriteLine($"  Staff: {s.Name}");

                    foreach (var t in s.Tasks)
                    {
                        Console.WriteLine($"    Task: {t.Title} | Completed: {t.IsCompleted}");
                    }
                }
            }
        }

        static void UpdateTask()
        {
            Console.Write("Task ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var task = db.TaskItems.Find(id);
            if (task != null)
            {
                task.IsCompleted = true;
                db.SaveChanges();
                Console.WriteLine("Task marked as completed.");
            }
        }

       
        static void DeleteTask()
        {
            Console.Write("Task ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var task = db.TaskItems.Find(id);
            if (task != null)
            {
                db.TaskItems.Remove(task);
                db.SaveChanges();
                Console.WriteLine("Task deleted successfully.");
            }
        }
    }
}
