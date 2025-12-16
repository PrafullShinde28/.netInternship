namespace Assignment04.Models
{
    
        public class Course
      { 
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        // foreign key
        public int StudentId { get; set; }
        // navigation property
        public Student Student { get; set; }
    }

    
}
