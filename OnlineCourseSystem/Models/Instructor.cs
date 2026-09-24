namespace OnlineCourseSystem.Models
{
    public class Instructor : User
    {
        public string Specialty { get; set; } = "";
        public override string GetRole() { return "Instructor"; }
    }
}