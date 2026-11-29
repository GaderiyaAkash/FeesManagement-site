using FeesManagementSystem.Models;

namespace FeesManagementSystem.Services
{
    public interface ITeacherService
    {
        Teacher? AuthenticateTeacher(string username, string password);
        Teacher? GetTeacherById(int teacherId);
        bool UpdateTeacher(Teacher teacher);
        bool ChangePassword(int teacherId, string oldPassword, string newPassword);
    }
}
