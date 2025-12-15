using System.ComponentModel.DataAnnotations;

namespace Assignment03p1
{
    public class Course 
    {
        [Key]
        public int CourseId { get; set; }
        public string CourseName { get; set; }

        // foreign key
        public int StudentId { get; set; }
        // navigation property
        public Student Student { get; set; }
    }
 
}
