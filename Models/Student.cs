namespace StudentManagementCQRS.Models
{
    public class Student
    {
        public int Id { get; set; }               
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string Department { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
