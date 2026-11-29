using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using FeesManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeesManagementSystem.Controllers
{
    public class CollectFeeController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IFeeService _feeService;
        private readonly IReceiptService _receiptService;
        private readonly ApplicationDbContext _context;

        public CollectFeeController(IStudentService studentService, IFeeService feeService, 
            IReceiptService receiptService, ApplicationDbContext context)
        {
            _studentService = studentService;
            _feeService = feeService;
            _receiptService = receiptService;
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

        public IActionResult SearchStudent(string searchTerm)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var students = _studentService.SearchStudents(searchTerm);
            return Json(students);
        }

        public IActionResult SelectStudent(int id)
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

            var pendingFees = _feeService.GetFeeRecordsByStudent(id).Where(f => f.PaymentStatus != "Paid").ToList();
            var totalPaid = _context.Payments.Where(p => p.StudentId == id).Sum(p => p.AmountPaid);
            var totalPending = pendingFees.Sum(f => f.RemainingBalance);

            var model = new CollectFeeViewModel
            {
                Student = student,
                PendingFees = pendingFees,
                TotalPaid = totalPaid,
                TotalPending = totalPending
            };

            return View(model);
        }

        public IActionResult Collect(int studentId, int feeRecordId)
        {
            if (HttpContext.Session.GetString("TeacherId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var student = _studentService.GetStudentById(studentId);
            var feeRecord = _feeService.GetFeeRecordById(feeRecordId);

            if (student == null || feeRecord == null)
            {
                return NotFound();
            }

            var model = new PaymentViewModel
            {
                StudentId = studentId,
                FeeRecordId = feeRecordId,
                StudentName = student.StudentName,
                FeeMonth = feeRecord.FeeMonth,
                TotalFees = feeRecord.TotalFees,
                PreviousBalance = feeRecord.PreviousBalance,
                Discount = feeRecord.Discount,
                RemainingBalance = feeRecord.RemainingBalance,
                PaymentMethods = new List<string> { "Cash", "UPI", "Google Pay", "PhonePe", "Bank Transfer" }
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Collect(PaymentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var feeRecord = _feeService.GetFeeRecordById(model.FeeRecordId);
                if (feeRecord == null)
                {
                    return NotFound();
                }

                var receiptNumber = _receiptService.GenerateReceiptNumber();

                var payment = new Payment
                {
                    StudentId = model.StudentId,
                    FeeRecordId = model.FeeRecordId,
                    ReceiptNumber = receiptNumber,
                    AmountPaid = model.AmountPaid,
                    PaymentMethod = model.PaymentMethod,
                    TransactionReference = model.TransactionReference,
                    PaymentDate = DateTime.Now,
                    Notes = model.Notes
                };

                _context.Payments.Add(payment);
                _context.SaveChanges();

                feeRecord.PaidAmount += model.AmountPaid;
                feeRecord.RemainingBalance -= model.AmountPaid;
                feeRecord.PaidDate = DateTime.Now;

                if (feeRecord.RemainingBalance <= 0)
                {
                    feeRecord.PaymentStatus = "Paid";
                    feeRecord.RemainingBalance = 0;
                }
                else
                {
                    feeRecord.PaymentStatus = "Partially Paid";
                }

                _context.SaveChanges();

                var student = _studentService.GetStudentById(model.StudentId);
                if (student == null) return NotFound();
                var settings = _context.Settings.FirstOrDefault() ?? new Settings();

                var receipt = new Receipt
                {
                    ReceiptNumber = receiptNumber,
                    PaymentId = payment.PaymentId,
                    StudentId = model.StudentId,
                    StudentName = student.StudentName,
                    ParentName = student.ParentName,
                    Class = student.Standard,
                    AcademicYear = student.AcademicYear,
                    FeeMonth = feeRecord.FeeMonth,
                    TotalFees = feeRecord.TotalFees,
                    PreviousBalance = feeRecord.PreviousBalance,
                    Discount = feeRecord.Discount,
                    AmountPaid = model.AmountPaid,
                    RemainingBalance = feeRecord.RemainingBalance,
                    PaymentMethod = model.PaymentMethod,
                    TransactionReference = model.TransactionReference,
                    PaymentDate = DateTime.Now,
                    TeacherSignature = HttpContext.Session.GetString("TeacherName")
                };

                _receiptService.CreateReceipt(receipt);

                TempData["SuccessMessage"] = "Payment collected successfully";
                return RedirectToAction("Receipt", new { id = receipt.ReceiptId });
            }

            model.PaymentMethods = new List<string> { "Cash", "UPI", "Google Pay", "PhonePe", "Bank Transfer" };
            return View(model);
        }

        public IActionResult Receipt(int id)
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
