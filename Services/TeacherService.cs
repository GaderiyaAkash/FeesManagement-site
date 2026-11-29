using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using BCrypt.Net;

namespace FeesManagementSystem.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ApplicationDbContext _context;

        public TeacherService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Teacher? AuthenticateTeacher(string username, string password)
        {
            var teacher = _context.Teachers.FirstOrDefault(t => t.Username == username && t.IsActive);
            if (teacher == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(password, teacher.PasswordHash))
                return null;

            teacher.LastLoginAt = DateTime.Now;
            _context.SaveChanges();

            return teacher;
        }

        public Teacher? GetTeacherById(int teacherId)
        {
            return _context.Teachers.Find(teacherId);
        }

        public bool UpdateTeacher(Teacher teacher)
        {
            try
            {
                _context.Teachers.Update(teacher);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ChangePassword(int teacherId, string oldPassword, string newPassword)
        {
            var teacher = _context.Teachers.Find(teacherId);
            if (teacher == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, teacher.PasswordHash))
                return false;

            teacher.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.SaveChanges();
            return true;
        }
    }
}
