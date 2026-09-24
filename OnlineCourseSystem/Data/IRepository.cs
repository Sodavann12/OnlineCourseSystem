using System.Data;

namespace OnlineCourseSystem.Data
{
    public interface IRepository<T>
    {
        DataTable GetAll();
        DataTable Search(string keyword);
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}