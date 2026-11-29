using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FeesManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _context.Students.OrderByDescending(s => s.CreatedAt).ToList();
        }

        public Student? GetStudentById(int studentId)
        {
            return _context.Students.Include(s => s.Payments).Include(s => s.FeeRecords).FirstOrDefault(s => s.StudentId == studentId);
        }

        public Student? GetStudentByStudentId(string studentId)
        {
            return _context.Students.FirstOrDefault(s => s.StudentId.ToString() == studentId);
        }

        public IEnumerable<Student> SearchStudents(string searchTerm)
        {
            return _context.Students
                .Where(s => s.StudentName.Contains(searchTerm) ||
                           s.ParentName.Contains(searchTerm) ||
                           s.MobileNumber.Contains(searchTerm) ||
                           s.StudentId.ToString().Contains(searchTerm))
                .OrderByDescending(s => s.CreatedAt)
                .ToList();
        }

        public bool AddStudent(Student student)
        {
            try
            {
                student.CreatedAt = DateTime.Now;
                _context.Students.Add(student);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateStudent(Student student)
        {
            try
            {
                student.UpdatedAt = DateTime.Now;
                _context.Students.Update(student);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteStudent(int studentId)
        {
            try
            {
                var student = _context.Students.Find(studentId);
                if (student == null) return false;

                _context.Students.Remove(student);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<Student> GetStudentsByClass(string standard)
        {
            return _context.Students.Where(s => s.Standard == standard).OrderByDescending(s => s.CreatedAt).ToList();
        }

        public IEnumerable<Student> GetRecentStudents(int count)
        {
            return _context.Students.OrderByDescending(s => s.CreatedAt).Take(count).ToList();
        }
    }
}
