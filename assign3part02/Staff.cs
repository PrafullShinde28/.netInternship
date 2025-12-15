namespace assign3part02
{
    class Staff 
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int ManagerId { get; set; }

        public Manager manager { get; set; }
        public List<TaskItem> Tasks { get; set; }
    }
}
