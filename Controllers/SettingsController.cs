using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITeacherService _teacherService;

        public SettingsController(ApplicationDbContext context, ITeacherService teacherService)
        {
            _context = context;
            _teacherService = teacherService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var settings = _context.Settings.FirstOrDefault();
            if (settings == null)
            {
                settings = new Settings
                {
                    TuitionClassName = "RPA Tuition Classes",
                    AcademicYear = "2024-2025",
                    MonthlyFeeDueDay = 10,
                    ReceiptNumberPrefix = "RPA",
                    Currency = "₹"
                };
                _context.Settings.Add(settings);
                _context.SaveChanges();
            }
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Settings settings)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingSettings = _context.Settings.FirstOrDefault();
                    if (existingSettings != null)
                    {
                        existingSettings.TuitionClassName = settings.TuitionClassName;
                        existingSettings.LogoPath = settings.LogoPath;
                        existingSettings.Address = settings.Address;
                        existingSettings.ContactNumber = settings.ContactNumber;
                        existingSettings.EmailAddress = settings.EmailAddress;
                        existingSettings.AcademicYear = settings.AcademicYear;
                        existingSettings.MonthlyFeeDueDay = settings.MonthlyFeeDueDay;
                        existingSettings.ReceiptNumberPrefix = settings.ReceiptNumberPrefix;
                        existingSettings.Currency = settings.Currency;
                        existingSettings.WhatsAppMessageTemplate = settings.WhatsAppMessageTemplate;
                        existingSettings.UpdatedAt = DateTime.Now;
                        _context.SaveChanges();
                    }
                    else
                    {
                        settings.CreatedAt = DateTime.Now;
                        _context.Settings.Add(settings);
                        _context.SaveChanges();
                    }
                    TempData["SuccessMessage"] = "Settings updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating settings");
                }
            }
            return View(settings);
        }

        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var teacherIdStr = HttpContext.Session.GetString("TeacherId");
            if (int.TryParse(teacherIdStr, out int teacherId))
            {
                var teacher = _context.Teachers.FirstOrDefault(t => t.TeacherId == teacherId);
                return View(teacher);
            }
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                var teacherIdStr = HttpContext.Session.GetString("TeacherId");
                if (int.TryParse(teacherIdStr, out int teacherId))
                {
                    var existingTeacher = _context.Teachers.FirstOrDefault(t => t.TeacherId == teacherId);
                    if (existingTeacher != null)
                    {
                        existingTeacher.FullName = teacher.FullName;
                        existingTeacher.Email = teacher.Email;
                        existingTeacher.MobileNumber = teacher.MobileNumber;
                        existingTeacher.Address = teacher.Address;
                        _context.SaveChanges();
                        HttpContext.Session.SetString("TeacherName", existingTeacher.FullName ?? existingTeacher.Username);
                        TempData["SuccessMessage"] = "Profile updated successfully";
                        return RedirectToAction(nameof(Profile));
                    }
                }
            }
            return View(teacher);
        }

        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var teacherIdStr = HttpContext.Session.GetString("TeacherId");
                if (int.TryParse(teacherIdStr, out int teacherId))
                {
                    var result = _teacherService.ChangePassword(teacherId, model.OldPassword, model.NewPassword);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "Password changed successfully";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Old password is incorrect");
                    }
                }
            }
            return View(model);
        }
    }
}
