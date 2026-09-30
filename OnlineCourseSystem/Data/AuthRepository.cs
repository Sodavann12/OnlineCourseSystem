using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    public class AuthRepository
    {
        // Returns the user's row if the username and password match an Admin account, otherwise null.
        public DataRow Login(string username, string passwordHash)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(
                "SELECT UserID, FullName, Username, Role FROM Users " +
                "WHERE Username = @u AND PasswordHash = @p AND Role = N'Admin'", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", passwordHash);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table.Rows.Count == 1 ? table.Rows[0] : null;
                }
            }
        }
    }
}
