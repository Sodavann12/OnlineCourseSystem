using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    public class LookupRepository
    {
        public DataTable GetCategories()
        {
            return Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName");
        }

        public DataTable GetInstructors()
        {
            return Query("SELECT UserID, FullName FROM Users WHERE Role = N'Instructor' ORDER BY FullName");
        }

        public DataTable GetStudents()
        {
            return Query("SELECT UserID, FullName FROM Users WHERE Role = N'Student' ORDER BY FullName");
        }

        // Includes Price so the Enrollment form can auto-fill the payment amount.
        public DataTable GetCoursesLookup()
        {
            return Query("SELECT CourseID, CourseName, Price FROM Courses ORDER BY CourseName");
        }

        private DataTable Query(string sql)
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(sql, conn))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
