namespace OnlineCourseSystem.Models
{
    public class Student : User
    {
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public override string GetRole() { return "Student"; }
    }
}