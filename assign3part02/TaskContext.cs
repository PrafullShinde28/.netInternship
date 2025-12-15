using Microsoft.EntityFrameworkCore;

namespace assign3part02
{
    class TaskContext : DbContext 
    {
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=ManagerDb;Trusted_Connection=True;");
        }

    }
}
