namespace Assignment04.Models
{
        public class Student 
        {
        public int StudentId { get; set; }
        public string StudName { get; set; }
        public string Age { get; set; }

        //navigation property
        //public ICollection<>
        public List<Course> courses { get; set; } = new List<Course>();
    }

    
}
