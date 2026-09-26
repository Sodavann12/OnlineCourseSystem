using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    // Students and Instructors are both rows in the Users table (see the UML:
    // both extend User). This repository manages either one, filtered by Role,
    // rather than duplicating almost-identical code in two classes.
    public class PersonRepository
    {
        private const string SelectSql = @"
            SELECT UserID, FullName, Username, Phone, Email, Specialty
            FROM Users
            WHERE Role = @role";

        public DataTable GetByRole(string role)
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(SelectSql + " ORDER BY FullName", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@role", role);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable SearchByRole(string role, string keyword)
        {
            string sql = SelectSql + " AND (FullName LIKE @kw OR Username LIKE @kw) ORDER BY FullName";
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(sql, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@role", role);
                adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // phone/email are used for Students, specialty for Instructors; pass "" for the ones that don't apply.
        public void Add(string role, string fullName, string username, string passwordHash,
                         string phone, string email, string specialty)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand(@"
                INSERT INTO Users (FullName, Username, PasswordHash, Role, Phone, Email, Specialty)
                VALUES (@name, @user, @pass, @role, @phone, @email, @spec)", conn))
            {
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", passwordHash);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@phone", (object)phone ?? "");
                cmd.Parameters.AddWithValue("@email", (object)email ?? "");
                cmd.Parameters.AddWithValue("@spec", (object)specialty ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Pass null for newPasswordHash to leave the password unchanged.
        public void Update(int userId, string fullName, string username,
                            string phone, string email, string specialty, string newPasswordHash)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"
                    UPDATE Users
                    SET FullName = @name, Username = @user, Phone = @phone, Email = @email, Specialty = @spec"
                    + (newPasswordHash != null ? ", PasswordHash = @pass" : "")
                    + " WHERE UserID = @id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@phone", (object)phone ?? "");
                    cmd.Parameters.AddWithValue("@email", (object)email ?? "");
                    cmd.Parameters.AddWithValue("@spec", (object)specialty ?? "");
                    if (newPasswordHash != null)
                        cmd.Parameters.AddWithValue("@pass", newPasswordHash);
                    cmd.Parameters.AddWithValue("@id", userId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int userId)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
