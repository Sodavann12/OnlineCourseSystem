using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    public static class DbHelper
    {
        private const string ConnectionString =
            "Server=DAVANN;Database=OnlineCourseDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}