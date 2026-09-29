using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    // Enrollment and Payment are a 1-to-1 pair (see the UML), so this repository
    // manages both together in a single transaction rather than separately.
    public class EnrollmentRepository
    {
        private const string SelectSql = @"
            SELECT e.EnrollmentID, e.StudentID, s.FullName AS StudentName,
                   e.CourseID, c.CourseName, e.EnrollmentDate, e.Status,
                   p.PaymentID, p.Amount, p.PaymentStatus
            FROM Enrollments e
            JOIN Users s   ON s.UserID   = e.StudentID
            JOIN Courses c ON c.CourseID = e.CourseID
            LEFT JOIN Payments p ON p.EnrollmentID = e.EnrollmentID";

        public DataTable GetAll()
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(SelectSql + " ORDER BY e.EnrollmentID", conn))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Enrollments (with payment info) belonging to one student, newest first.
        public DataTable GetByStudent(int studentId)
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(@"
                SELECT e.EnrollmentID, e.CourseID, c.CourseName, u.FullName AS Instructor,
                       e.EnrollmentDate, e.Status, p.Amount, p.PaymentStatus
                FROM Enrollments e
                JOIN Courses c ON c.CourseID = e.CourseID
                JOIN Users u   ON u.UserID   = c.InstructorID
                LEFT JOIN Payments p ON p.EnrollmentID = e.EnrollmentID
                WHERE e.StudentID = @sid
                ORDER BY e.EnrollmentDate DESC, e.EnrollmentID DESC", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@sid", studentId);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable Search(string keyword)
        {
            string sql = SelectSql + @"
                WHERE s.FullName LIKE @kw OR c.CourseName LIKE @kw
                ORDER BY e.EnrollmentID";
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(sql, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Creates an Enrollment and its matching Payment together.
        public void Add(int studentId, int courseId, string status, decimal amount, string paymentStatus)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int enrollmentId;
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Enrollments (StudentID, CourseID, EnrollmentDate, Status)
                            OUTPUT INSERTED.EnrollmentID
                            VALUES (@sid, @cid, GETDATE(), @status)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@sid", studentId);
                            cmd.Parameters.AddWithValue("@cid", courseId);
                            cmd.Parameters.AddWithValue("@status", status);
                            enrollmentId = (int)cmd.ExecuteScalar();
                        }

                        using (var cmd = new SqlCommand(@"
                            INSERT INTO Payments (EnrollmentID, Amount, PaymentDate, PaymentStatus)
                            VALUES (@eid, @amount, GETDATE(), @pstatus)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@eid", enrollmentId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@pstatus", paymentStatus);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Updates the enrollment status and the linked payment's amount/status together.
        public void Update(int enrollmentId, string status, decimal amount, string paymentStatus)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(
                            "UPDATE Enrollments SET Status = @status WHERE EnrollmentID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@id", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand(
                            "UPDATE Payments SET Amount = @amount, PaymentStatus = @pstatus WHERE EnrollmentID = @id",
                            conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@pstatus", paymentStatus);
                            cmd.Parameters.AddWithValue("@id", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // Deletes the payment first, then the enrollment (the database has no cascade between them).
        public void Delete(int enrollmentId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(
                            "DELETE FROM Payments WHERE EnrollmentID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand(
                            "DELETE FROM Enrollments WHERE EnrollmentID = @id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
