using Microsoft.EntityFrameworkCore;

namespace Assignment03p1
{
    class SbContext : DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=Student1DB;Trusted_Connection=True;");
        }

    }

}
