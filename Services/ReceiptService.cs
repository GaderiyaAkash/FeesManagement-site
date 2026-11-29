using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace FeesManagementSystem.Services
{
    public class ReceiptService : IReceiptService
    {
        private readonly ApplicationDbContext _context;

        public ReceiptService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Receipt? GetReceiptById(int receiptId)
        {
            return _context.Receipts.Include(r => r.Payment).FirstOrDefault(r => r.ReceiptId == receiptId);
        }

        public Receipt? GetReceiptByNumber(string receiptNumber)
        {
            return _context.Receipts.Include(r => r.Payment).FirstOrDefault(r => r.ReceiptNumber == receiptNumber);
        }

        public IEnumerable<Receipt> GetAllReceipts()
        {
            return _context.Receipts.OrderByDescending(r => r.CreatedAt).ToList();
        }

        public IEnumerable<Receipt> GetReceiptsByStudent(int studentId)
        {
            return _context.Receipts.Where(r => r.StudentId == studentId).OrderByDescending(r => r.CreatedAt).ToList();
        }

        public string GenerateReceiptNumber()
        {
            var settings = _context.Settings.FirstOrDefault();
            if (settings == null) return $"REC{DateTime.Now:yyyyMMddHHmmss}";

            var prefix = settings.ReceiptNumberPrefix;
            var lastReceipt = _context.Receipts.OrderByDescending(r => r.ReceiptId).FirstOrDefault();
            
            if (lastReceipt == null)
            {
                return $"{prefix}000001";
            }

            var lastNumber = lastReceipt.ReceiptNumber.Replace(prefix, "");
            if (int.TryParse(lastNumber, out int number))
            {
                return $"{prefix}{(number + 1):D6}";
            }

            return $"{prefix}{DateTime.Now:yyyyMMddHHmmss}";
        }

        public bool CreateReceipt(Receipt receipt)
        {
            try
            {
                receipt.CreatedAt = DateTime.Now;
                _context.Receipts.Add(receipt);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public byte[] GeneratePdfReceipt(Receipt receipt, Settings settings)
        {
            using (var ms = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 50, 50, 50, 50);
                var writer = PdfWriter.GetInstance(document, ms);
                document.Open();

                // Title
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);

                var title = new Paragraph(settings.TuitionClassName, titleFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(title);

                document.Add(new Paragraph(" ", normalFont));

                var subtitle = new Paragraph("OFFICIAL FEE PAYMENT RECEIPT", boldFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(subtitle);

                document.Add(new Paragraph(" ", normalFont));

                // Receipt details
                var receiptTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10f,
                    SpacingAfter = 10f
                };

                receiptTable.SetWidths(new float[] { 1, 1 });

                receiptTable.AddCell(new PdfPCell(new Phrase("Receipt Number:", boldFont)) { Border = Rectangle.NO_BORDER });
                receiptTable.AddCell(new PdfPCell(new Phrase(receipt.ReceiptNumber, normalFont)) { Border = Rectangle.NO_BORDER });

                receiptTable.AddCell(new PdfPCell(new Phrase("Payment Date:", boldFont)) { Border = Rectangle.NO_BORDER });
                receiptTable.AddCell(new PdfPCell(new Phrase(receipt.PaymentDate.ToString("dd-MM-yyyy"), normalFont)) { Border = Rectangle.NO_BORDER });

                document.Add(receiptTable);

                document.Add(new Paragraph(" ", normalFont));

                // Student details
                var studentTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10f,
                    SpacingAfter = 10f
                };

                studentTable.SetWidths(new float[] { 1, 1 });

                studentTable.AddCell(new PdfPCell(new Phrase("Student Name:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.StudentName, normalFont)) { Border = Rectangle.NO_BORDER });

                studentTable.AddCell(new PdfPCell(new Phrase("Student ID:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.StudentId.ToString(), normalFont)) { Border = Rectangle.NO_BORDER });

                studentTable.AddCell(new PdfPCell(new Phrase("Parent Name:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.ParentName, normalFont)) { Border = Rectangle.NO_BORDER });

                studentTable.AddCell(new PdfPCell(new Phrase("Class:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.Class, normalFont)) { Border = Rectangle.NO_BORDER });

                studentTable.AddCell(new PdfPCell(new Phrase("Academic Year:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.AcademicYear, normalFont)) { Border = Rectangle.NO_BORDER });

                studentTable.AddCell(new PdfPCell(new Phrase("Fee Month:", boldFont)) { Border = Rectangle.NO_BORDER });
                studentTable.AddCell(new PdfPCell(new Phrase(receipt.FeeMonth, normalFont)) { Border = Rectangle.NO_BORDER });

                document.Add(studentTable);

                document.Add(new Paragraph(" ", normalFont));

                // Fee details
                var feeTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10f,
                    SpacingAfter = 10f
                };

                feeTable.SetWidths(new float[] { 1, 1 });

                feeTable.AddCell(new PdfPCell(new Phrase("Total Fees:", boldFont)) { Border = Rectangle.NO_BORDER });
                feeTable.AddCell(new PdfPCell(new Phrase($"{settings.Currency} {receipt.TotalFees:F2}", normalFont)) { Border = Rectangle.NO_BORDER });

                feeTable.AddCell(new PdfPCell(new Phrase("Previous Balance:", boldFont)) { Border = Rectangle.NO_BORDER });
                feeTable.AddCell(new PdfPCell(new Phrase($"{settings.Currency} {receipt.PreviousBalance:F2}", normalFont)) { Border = Rectangle.NO_BORDER });

                feeTable.AddCell(new PdfPCell(new Phrase("Discount:", boldFont)) { Border = Rectangle.NO_BORDER });
                feeTable.AddCell(new PdfPCell(new Phrase($"{settings.Currency} {receipt.Discount:F2}", normalFont)) { Border = Rectangle.NO_BORDER });

                feeTable.AddCell(new PdfPCell(new Phrase("Amount Paid:", boldFont)) { Border = Rectangle.NO_BORDER });
                feeTable.AddCell(new PdfPCell(new Phrase($"{settings.Currency} {receipt.AmountPaid:F2}", normalFont)) { Border = Rectangle.NO_BORDER });

                feeTable.AddCell(new PdfPCell(new Phrase("Remaining Balance:", boldFont)) { Border = Rectangle.NO_BORDER });
                feeTable.AddCell(new PdfPCell(new Phrase($"{settings.Currency} {receipt.RemainingBalance:F2}", normalFont)) { Border = Rectangle.NO_BORDER });

                document.Add(feeTable);

                document.Add(new Paragraph(" ", normalFont));

                // Payment details
                var paymentTable = new PdfPTable(2)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10f,
                    SpacingAfter = 10f
                };

                paymentTable.SetWidths(new float[] { 1, 1 });

                paymentTable.AddCell(new PdfPCell(new Phrase("Payment Method:", boldFont)) { Border = Rectangle.NO_BORDER });
                paymentTable.AddCell(new PdfPCell(new Phrase(receipt.PaymentMethod, normalFont)) { Border = Rectangle.NO_BORDER });

                paymentTable.AddCell(new PdfPCell(new Phrase("Transaction Reference:", boldFont)) { Border = Rectangle.NO_BORDER });
                paymentTable.AddCell(new PdfPCell(new Phrase(receipt.TransactionReference ?? "N/A", normalFont)) { Border = Rectangle.NO_BORDER });

                document.Add(paymentTable);

                document.Add(new Paragraph(" ", normalFont));
                document.Add(new Paragraph(" ", normalFont));

                // Signature
                var signatureParagraph = new Paragraph($"Teacher Signature: _________________", normalFont)
                {
                    Alignment = Element.ALIGN_RIGHT
                };
                document.Add(signatureParagraph);

                document.Close();
                return ms.ToArray();
            }
        }
    }
}
