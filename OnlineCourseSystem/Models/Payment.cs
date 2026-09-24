using System;

namespace OnlineCourseSystem.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int EnrollmentID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentStatus { get; set; } = "Pending";
    }
}
