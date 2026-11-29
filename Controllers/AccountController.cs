using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ITeacherService _teacherService;
        private readonly ApplicationDbContext _context;

        public AccountController(ITeacherService teacherService, ApplicationDbContext context)
        {
            _teacherService = teacherService;
            _context = context;
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("TeacherId") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var teacher = _teacherService.AuthenticateTeacher(model.Username, model.Password);
                if (teacher != null)
                {
                    HttpContext.Session.SetString("TeacherId", teacher.TeacherId.ToString());
                    HttpContext.Session.SetString("TeacherName", teacher.FullName ?? teacher.Username);
                    HttpContext.Session.SetString("TeacherEmail", teacher.Email);

                    if (model.RememberMe)
                    {
                        HttpContext.Session.SetString("RememberMe", "true");
                    }

                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password");
                }
            }
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login");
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
                        return RedirectToAction("Index", "Dashboard");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Old password is incorrect");
                    }
                }
            }
            return View(model);
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }
    }
}
