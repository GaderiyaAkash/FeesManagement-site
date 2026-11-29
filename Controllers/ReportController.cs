using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeesManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;
        private readonly IFeeService _feeService;
        private readonly IStudentService _studentService;
        private readonly ApplicationDbContext _context;

        public ReportController(IReportService reportService, IFeeService feeService, 
            IStudentService studentService, ApplicationDbContext context)
        {
            _reportService = reportService;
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
            return View();
        }

        public IActionResult DailyCollection(DateTime? date)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var selectedDate = date ?? DateTime.Now;
            var collection = _reportService.GetDailyCollection(selectedDate);
            ViewBag.Date = selectedDate;
            ViewBag.Collection = collection;
            return View();
        }

        public IActionResult WeeklyCollection(DateTime? startDate, DateTime? endDate)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var start = startDate ?? DateTime.Now.AddDays(-7);
            var end = endDate ?? DateTime.Now;
            var collection = _reportService.GetWeeklyCollection(start, end);
            ViewBag.StartDate = start;
            ViewBag.EndDate = end;
            ViewBag.Collection = collection;
            return View();
        }

        public IActionResult MonthlyCollection(int? month, int? year)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var selectedMonth = month ?? DateTime.Now.Month;
            var selectedYear = year ?? DateTime.Now.Year;
            var collection = _reportService.GetMonthlyCollection(selectedMonth, selectedYear);
            ViewBag.Month = selectedMonth;
            ViewBag.Year = selectedYear;
            ViewBag.Collection = collection;
            return View();
        }

        public IActionResult YearlyCollection(int? year)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var selectedYear = year ?? DateTime.Now.Year;
            var collection = _reportService.GetYearlyCollection(selectedYear);
            ViewBag.Year = selectedYear;
            ViewBag.Collection = collection;
            return View();
        }

        public IActionResult StudentWise()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _reportService.GetAllStudents();
            return View(students);
        }

        public IActionResult ClassWise(string standard)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = string.IsNullOrEmpty(standard) 
                ? _reportService.GetAllStudents() 
                : _reportService.GetStudentsByClass(standard);
            ViewBag.SelectedClass = standard;
            return View(students);
        }

        public IActionResult PendingFees()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var pendingFees = _reportService.GetPendingFees();
            return View(pendingFees);
        }

        public IActionResult PaymentMethodReport(DateTime? startDate, DateTime? endDate)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var start = startDate ?? DateTime.Now.AddDays(-30);
            var end = endDate ?? DateTime.Now;
            var report = _reportService.GetPaymentMethodReport(start, end);
            ViewBag.StartDate = start;
            ViewBag.EndDate = end;
            return View(report);
        }

        public IActionResult ExportPaymentHistoryToExcel()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var payments = _context.Payments.Include(p => p.Student).OrderByDescending(p => p.PaymentDate).ToList();
            var excelBytes = _reportService.GenerateExcelReport("PaymentHistory", payments);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PaymentHistory.xlsx");
        }

        public IActionResult ExportPendingFeesToExcel()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var pendingFees = _reportService.GetPendingFees();
            var excelBytes = _reportService.GenerateExcelReport("PendingFees", pendingFees);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PendingFees.xlsx");
        }
    }
}
