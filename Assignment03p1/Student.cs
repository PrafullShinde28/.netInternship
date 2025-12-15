namespace Assignment03p1
{
   public class Student 
    {

        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }

        //navigation property
        //public ICollection<>
        public List<Course> courses { get; set; }
    }
 
}
