using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ApplicationDbContext _context;

        public StudentController(IStudentService studentService, ApplicationDbContext context)
        {
            _studentService = studentService;
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _studentService.GetAllStudents();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                if (_studentService.AddStudent(student))
                {
                    TempData["SuccessMessage"] = "Student added successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error adding student");
            }
            return View(student);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                if (_studentService.UpdateStudent(student))
                {
                    TempData["SuccessMessage"] = "Student updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error updating student");
            }
            return View(student);
        }

        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_studentService.DeleteStudent(id))
            {
                TempData["SuccessMessage"] = "Student deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Delete), id);
        }

        public IActionResult Search(string searchTerm)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _studentService.SearchStudents(searchTerm);
            return View("Index", students);
        }
    }
}
