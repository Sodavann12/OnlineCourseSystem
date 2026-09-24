namespace OnlineCourseSystem.Models
{
    public class Admin : User
    {
        public override string GetRole() { return "Admin"; }
    }
}