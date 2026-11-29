using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class ClassController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var classes = _context.Classes.OrderByDescending(c => c.ClassName).ToList();
            return View(classes);
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var classObj = _context.Classes.Find(id);
            if (classObj == null)
            {
                return NotFound();
            }
            return View(classObj);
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
        public IActionResult Create(Class classObj)
        {
            if (ModelState.IsValid)
            {
                classObj.CreatedAt = DateTime.Now;
                _context.Classes.Add(classObj);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class created successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(classObj);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var classObj = _context.Classes.Find(id);
            if (classObj == null)
            {
                return NotFound();
            }
            return View(classObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Class classObj)
        {
            if (ModelState.IsValid)
            {
                _context.Classes.Update(classObj);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class updated successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(classObj);
        }

        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var classObj = _context.Classes.Find(id);
            if (classObj == null)
            {
                return NotFound();
            }
            return View(classObj);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var classObj = _context.Classes.Find(id);
            if (classObj != null)
            {
                _context.Classes.Remove(classObj);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Class deleted successfully";
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ViewStudents(string className)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _context.Students.Where(s => s.Standard == className).ToList();
            ViewBag.ClassName = className;
            return View(students);
        }
    }
}
