using FeesManagementSystem.Models;

namespace FeesManagementSystem.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();
        Student? GetStudentById(int studentId);
        Student? GetStudentByStudentId(string studentId);
        IEnumerable<Student> SearchStudents(string searchTerm);
        bool AddStudent(Student student);
        bool UpdateStudent(Student student);
        bool DeleteStudent(int studentId);
        IEnumerable<Student> GetStudentsByClass(string standard);
        IEnumerable<Student> GetRecentStudents(int count);
    }
}
