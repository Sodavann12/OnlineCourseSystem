using System.Data;
using System.Data.SqlClient;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Data
{
    public class CourseRepository : IRepository<Course>
    {
        private const string SelectSql = @"
            SELECT c.CourseID, c.CourseName, c.Description, c.Price,
                   c.InstructorID, u.FullName AS Instructor,
                   c.CategoryID, cat.CategoryName AS Category
            FROM Courses c
            JOIN Users u        ON u.UserID       = c.InstructorID
            JOIN Categories cat ON cat.CategoryID = c.CategoryID";

        public DataTable GetAll()
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(SelectSql + " ORDER BY c.CourseID", conn))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable Search(string keyword)
        {
            string sql = SelectSql + @"
                WHERE c.CourseName LIKE @kw OR cat.CategoryName LIKE @kw OR u.FullName LIKE @kw
                ORDER BY c.CourseID";
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(sql, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void Add(Course c)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(@"
                INSERT INTO Courses (CourseName, Description, Price, InstructorID, CategoryID)
                VALUES (@name, @desc, @price, @inst, @cat)", conn))
            {
                FillParameters(cmd, c);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Course c)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(@"
                UPDATE Courses
                SET CourseName = @name, Description = @desc, Price = @price,
                    InstructorID = @inst, CategoryID = @cat
                WHERE CourseID = @id", conn))
            {
                FillParameters(cmd, c);
                cmd.Parameters.AddWithValue("@id", c.CourseID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand("DELETE FROM Courses WHERE CourseID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void FillParameters(SqlCommand cmd, Course c)
        {
            cmd.Parameters.AddWithValue("@name", c.CourseName);
            cmd.Parameters.AddWithValue("@desc", c.Description);
            cmd.Parameters.AddWithValue("@price", c.Price);
            cmd.Parameters.AddWithValue("@inst", c.InstructorID);
            cmd.Parameters.AddWithValue("@cat", c.CategoryID);
        }
    }
}