using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class PendingFeeController : Controller
    {
        private readonly IFeeService _feeService;
        private readonly ApplicationDbContext _context;

        public PendingFeeController(IFeeService feeService, ApplicationDbContext context)
        {
            _feeService = feeService;
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var pendingFees = _feeService.GetPendingFeeRecords();
            return View(pendingFees);
        }

        public IActionResult Overdue()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var overdueFees = _feeService.GetOverdueFeeRecords();
            return View("Index", overdueFees);
        }

        public IActionResult SendWhatsAppReminder(int id)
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

            var settings = _context.Settings.FirstOrDefault();
            var message = settings?.WhatsAppMessageTemplate ?? 
                "Dear Parent, this is a reminder from RPA Tuition Classes that your child's tuition fees are pending. Please complete the payment at your earliest convenience. Thank you.";

            var mobileNumber = feeRecord.Student.MobileNumber;
            var encodedMessage = System.Web.HttpUtility.UrlEncode(message);
            var whatsappUrl = $"https://wa.me/{mobileNumber}?text={encodedMessage}";

            return Redirect(whatsappUrl);
        }
    }
}
