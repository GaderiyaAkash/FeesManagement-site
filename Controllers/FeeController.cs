using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class FeeController : Controller
    {
        private readonly IFeeService _feeService;
        private readonly IStudentService _studentService;
        private readonly ApplicationDbContext _context;

        public FeeController(IFeeService feeService, IStudentService studentService, ApplicationDbContext context)
        {
            _feeService = feeService;
            _studentService = studentService;
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var feeRecords = _feeService.GetAllFeeRecords();
            return View(feeRecords);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _studentService.GetAllStudents();
            ViewBag.StudentList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "StudentId", "StudentName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FeeRecord feeRecord)
        {
            if (ModelState.IsValid)
            {
                if (_feeService.CreateFeeRecord(feeRecord))
                {
                    TempData["SuccessMessage"] = "Fee record created successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error creating fee record");
            }
            var students = _studentService.GetAllStudents();
            ViewBag.StudentList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "StudentId", "StudentName");
            return View(feeRecord);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var feeRecord = _feeService.GetFeeRecordById(id);
            if (feeRecord == null)
            {
                return NotFound();
            }
            var students = _studentService.GetAllStudents();
            ViewBag.StudentList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "StudentId", "StudentName");
            return View(feeRecord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FeeRecord feeRecord)
        {
            if (ModelState.IsValid)
            {
                if (_feeService.UpdateFeeRecord(feeRecord))
                {
                    TempData["SuccessMessage"] = "Fee record updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error updating fee record");
            }
            var students = _studentService.GetAllStudents();
            ViewBag.StudentList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "StudentId", "StudentName");
            return View(feeRecord);
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var feeRecord = _feeService.GetFeeRecordById(id);
            if (feeRecord == null)
            {
                return NotFound();
            }
            return View(feeRecord);
        }
    }
}
