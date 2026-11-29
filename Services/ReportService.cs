using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace FeesManagementSystem.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public decimal GetDailyCollection(DateTime date)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Date == date.Date)
                .Sum(p => p.AmountPaid);
        }

        public decimal GetWeeklyCollection(DateTime startDate, DateTime endDate)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Date >= startDate.Date && p.PaymentDate.Date <= endDate.Date)
                .Sum(p => p.AmountPaid);
        }

        public decimal GetMonthlyCollection(int month, int year)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Month == month && p.PaymentDate.Year == year)
                .Sum(p => p.AmountPaid);
        }

        public decimal GetYearlyCollection(int year)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Year == year)
                .Sum(p => p.AmountPaid);
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _context.Students.OrderByDescending(s => s.CreatedAt).ToList();
        }

        public IEnumerable<Student> GetStudentsByClass(string standard)
        {
            return _context.Students.Where(s => s.Standard == standard).OrderByDescending(s => s.CreatedAt).ToList();
        }

        public IEnumerable<FeeRecord> GetPendingFees()
        {
            return _context.FeeRecords
                .Include(f => f.Student)
                .Where(f => f.PaymentStatus != "Paid")
                .OrderBy(f => f.DueDate)
                .ToList();
        }

        public Dictionary<string, decimal> GetPaymentMethodReport(DateTime startDate, DateTime endDate)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Date >= startDate.Date && p.PaymentDate.Date <= endDate.Date)
                .GroupBy(p => p.PaymentMethod)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.AmountPaid));
        }

        public byte[] GenerateExcelReport(string reportType, object data)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Report");

                if (reportType == "PaymentHistory")
                {
                    var payments = (IEnumerable<Payment>)data;
                    worksheet.Cell("A1").Value = "Receipt Number";
                    worksheet.Cell("B1").Value = "Student Name";
                    worksheet.Cell("C1").Value = "Class";
                    worksheet.Cell("D1").Value = "Payment Date";
                    worksheet.Cell("E1").Value = "Fee Month";
                    worksheet.Cell("F1").Value = "Amount Paid";
                    worksheet.Cell("G1").Value = "Payment Method";

                    int row = 2;
                    foreach (var payment in payments)
                    {
                        var student = _context.Students.Find(payment.StudentId);
                        worksheet.Cell(row, 1).Value = payment.ReceiptNumber;
                        worksheet.Cell(row, 2).Value = student?.StudentName ?? "";
                        worksheet.Cell(row, 3).Value = student?.Standard ?? "";
                        worksheet.Cell(row, 4).Value = payment.PaymentDate.ToString("dd-MM-yyyy");
                        worksheet.Cell(row, 5).Value = payment.FeeRecord.FeeMonth;
                        worksheet.Cell(row, 6).Value = payment.AmountPaid;
                        worksheet.Cell(row, 7).Value = payment.PaymentMethod;
                        row++;
                    }
                }
                else if (reportType == "PendingFees")
                {
                    var feeRecords = (IEnumerable<FeeRecord>)data;
                    worksheet.Cell("A1").Value = "Student Name";
                    worksheet.Cell("B1").Value = "Parent Contact";
                    worksheet.Cell("C1").Value = "Class";
                    worksheet.Cell("D1").Value = "Monthly Fees";
                    worksheet.Cell("E1").Value = "Total Paid";
                    worksheet.Cell("F1").Value = "Pending Amount";
                    worksheet.Cell("G1").Value = "Due Date";
                    worksheet.Cell("H1").Value = "Status";

                    int row = 2;
                    foreach (var fee in feeRecords)
                    {
                        worksheet.Cell(row, 1).Value = fee.Student.StudentName;
                        worksheet.Cell(row, 2).Value = fee.Student.MobileNumber;
                        worksheet.Cell(row, 3).Value = fee.Student.Standard;
                        worksheet.Cell(row, 4).Value = fee.Student.MonthlyFees;
                        worksheet.Cell(row, 5).Value = fee.PaidAmount;
                        worksheet.Cell(row, 6).Value = fee.RemainingBalance;
                        worksheet.Cell(row, 7).Value = fee.DueDate.ToString("dd-MM-yyyy");
                        worksheet.Cell(row, 8).Value = fee.PaymentStatus;
                        row++;
                    }
                }

                worksheet.Columns().AdjustToContents();

                using (var ms = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(ms);
                    return ms.ToArray();
                }
            }
        }
    }
}
