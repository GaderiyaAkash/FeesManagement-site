using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeesManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IFeeService _feeService;
        private readonly ApplicationDbContext _context;

        public DashboardController(IStudentService studentService, IFeeService feeService, ApplicationDbContext context)
        {
            _studentService = studentService;
            _feeService = feeService;
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new DashboardViewModel
            {
                TotalStudents = _studentService.GetAllStudents().Count(),
                ActiveStudents = _studentService.GetAllStudents().Count(s => s.StudentStatus == "Active"),
                TotalFees = _studentService.GetAllStudents().Sum(s => s.MonthlyFees),
                TotalFeesCollected = _feeService.GetTotalFeesCollected(),
                PendingFees = _feeService.GetTotalPendingFees(),
                TodayCollection = _feeService.GetTodayCollection(),
                MonthlyCollection = _feeService.GetMonthlyCollection(DateTime.Now.Month, DateTime.Now.Year),
                RecentPayments = _context.Payments.Include(p => p.Student).OrderByDescending(p => p.PaymentDate).Take(5).ToList(),
                RecentAdmissions = _studentService.GetRecentStudents(5).ToList(),
                UpcomingDueDates = _context.FeeRecords.Include(f => f.Student)
                    .Where(f => f.PaymentStatus != "Paid" && f.DueDate >= DateTime.Now && f.DueDate <= DateTime.Now.AddDays(7))
                    .OrderBy(f => f.DueDate)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult GetChartData()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return Json(new { success = false });
            }

            var monthlyData = new List<object>();
            for (int i = 1; i <= 12; i++)
            {
                monthlyData.Add(new
                {
                    month = i,
                    amount = _feeService.GetMonthlyCollection(i, DateTime.Now.Year)
                });
            }

            var paidFees = _feeService.GetTotalFeesCollected();
            var pendingFees = _feeService.GetTotalPendingFees();

            var classDistribution = _studentService.GetAllStudents()
                .GroupBy(s => s.Standard)
                .Select(g => new { className = g.Key, count = g.Count() })
                .ToList();

            return Json(new
            {
                success = true,
                monthlyData = monthlyData,
                paidFees = paidFees,
                pendingFees = pendingFees,
                classDistribution = classDistribution
            });
        }
    }
}
