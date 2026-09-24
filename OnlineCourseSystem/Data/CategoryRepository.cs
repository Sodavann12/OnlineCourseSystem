using System.Data;
using System.Data.SqlClient;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Data
{
    public class CategoryRepository : IRepository<Category>
    {
        private const string SelectSql =
            "SELECT CategoryID, CategoryName FROM Categories";

        public DataTable GetAll()
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(SelectSql + " ORDER BY CategoryID", conn))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable Search(string keyword)
        {
            string sql = SelectSql + " WHERE CategoryName LIKE @kw ORDER BY CategoryID";
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(sql, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void Add(Category c)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(
                "INSERT INTO Categories (CategoryName) VALUES (@name)", conn))
            {
                cmd.Parameters.AddWithValue("@name", c.CategoryName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Category c)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(
                "UPDATE Categories SET CategoryName = @name WHERE CategoryID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@name", c.CategoryName);
                cmd.Parameters.AddWithValue("@id", c.CategoryID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(
                "DELETE FROM Categories WHERE CategoryID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}