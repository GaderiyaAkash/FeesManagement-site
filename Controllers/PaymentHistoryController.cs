using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class PaymentHistoryController : Controller
    {
        private readonly IReceiptService _receiptService;
        private readonly ApplicationDbContext _context;

        public PaymentHistoryController(IReceiptService receiptService, ApplicationDbContext context)
        {
            _receiptService = receiptService;
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var receipts = _receiptService.GetAllReceipts();
            return View(receipts);
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var receipt = _receiptService.GetReceiptById(id);
            if (receipt == null)
            {
                return NotFound();
            }
            return View(receipt);
        }

        public IActionResult Search(string searchTerm)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var receipts = _context.Receipts
                .Where(r => r.StudentName.Contains(searchTerm) || 
                           r.ReceiptNumber.Contains(searchTerm) ||
                           r.StudentId.ToString().Contains(searchTerm))
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
            return View("Index", receipts);
        }

        public IActionResult Filter(string paymentMethod, DateTime? startDate, DateTime? endDate)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var query = _context.Receipts.AsQueryable();

            if (!string.IsNullOrEmpty(paymentMethod))
            {
                query = query.Where(r => r.PaymentMethod == paymentMethod);
            }

            if (startDate.HasValue)
            {
                query = query.Where(r => r.PaymentDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(r => r.PaymentDate <= endDate.Value);
            }

            var receipts = query.OrderByDescending(r => r.CreatedAt).ToList();
            return View("Index", receipts);
        }

        public IActionResult DownloadPdf(int id)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var receipt = _receiptService.GetReceiptById(id);
            if (receipt == null)
            {
                return NotFound();
            }

            var settings = _context.Settings.FirstOrDefault() ?? new Settings();
            var pdfBytes = _receiptService.GeneratePdfReceipt(receipt, settings);

            return File(pdfBytes, "application/pdf", $"Receipt_{receipt.ReceiptNumber}.pdf");
        }
    }
}
