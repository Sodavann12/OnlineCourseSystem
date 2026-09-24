using System;

namespace OnlineCourseSystem.Models
{
    public class Course
    {
        private decimal _price;

        public int CourseID { get; set; }
        public string CourseName { get; set; } = "";
        public string Description { get; set; } = "";
        public int InstructorID { get; set; }
        public int CategoryID { get; set; }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }
    }
}