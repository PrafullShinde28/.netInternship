using Microsoft.EntityFrameworkCore;

namespace Assignment04.Models
{
  
        public class StudentContext : DbContext 
      {
        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB;Database=StudentDbWeb04;Trusted_Connection=True;");
        }



    }

    
}
