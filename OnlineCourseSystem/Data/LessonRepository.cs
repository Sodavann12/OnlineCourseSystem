using System.Data;
using System.Data.SqlClient;

namespace OnlineCourseSystem.Data
{
    public class LessonRepository
    {
        public DataTable GetByCourse(int courseId)
        {
            using (var conn = DbHelper.GetConnection())
            using (var adapter = new SqlDataAdapter(@"
                SELECT LessonID, Title, Content, VideoUrl
                FROM Lessons
                WHERE CourseID = @cid
                ORDER BY LessonID", conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@cid", courseId);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
