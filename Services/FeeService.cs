using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FeesManagementSystem.Services
{
    public class FeeService : IFeeService
    {
        private readonly ApplicationDbContext _context;

        public FeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<FeeRecord> GetAllFeeRecords()
        {
            return _context.FeeRecords.Include(f => f.Student).OrderByDescending(f => f.CreatedAt).ToList();
        }

        public FeeRecord? GetFeeRecordById(int feeRecordId)
        {
            return _context.FeeRecords.Include(f => f.Student).FirstOrDefault(f => f.FeeRecordId == feeRecordId);
        }

        public IEnumerable<FeeRecord> GetFeeRecordsByStudent(int studentId)
        {
            return _context.FeeRecords.Where(f => f.StudentId == studentId).OrderByDescending(f => f.CreatedAt).ToList();
        }

        public IEnumerable<FeeRecord> GetPendingFeeRecords()
        {
            return _context.FeeRecords
                .Include(f => f.Student)
                .Where(f => f.PaymentStatus != "Paid")
                .OrderBy(f => f.DueDate)
                .ToList();
        }

        public IEnumerable<FeeRecord> GetOverdueFeeRecords()
        {
            return _context.FeeRecords
                .Include(f => f.Student)
                .Where(f => f.PaymentStatus != "Paid" && f.DueDate < DateTime.Now)
                .OrderBy(f => f.DueDate)
                .ToList();
        }

        public bool CreateFeeRecord(FeeRecord feeRecord)
        {
            try
            {
                feeRecord.CreatedAt = DateTime.Now;
                feeRecord.Student = null;
                feeRecord.RemainingBalance = feeRecord.TotalFees
                    + feeRecord.AdmissionFees
                    + feeRecord.ExaminationFees
                    + feeRecord.AdditionalCharges
                    + feeRecord.PreviousBalance
                    - feeRecord.Discount
                    - feeRecord.PaidAmount;
                if (feeRecord.RemainingBalance < 0)
                {
                    feeRecord.RemainingBalance = 0;
                }
                _context.FeeRecords.Add(feeRecord);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateFeeRecord(FeeRecord feeRecord)
        {
            try
            {
                feeRecord.Student = null;
                feeRecord.RemainingBalance = feeRecord.TotalFees
                    + feeRecord.AdmissionFees
                    + feeRecord.ExaminationFees
                    + feeRecord.AdditionalCharges
                    + feeRecord.PreviousBalance
                    - feeRecord.Discount
                    - feeRecord.PaidAmount;
                if (feeRecord.RemainingBalance < 0)
                {
                    feeRecord.RemainingBalance = 0;
                }
                _context.FeeRecords.Update(feeRecord);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public decimal GetTotalFeesCollected()
        {
            return _context.Payments.Sum(p => p.AmountPaid);
        }

        public decimal GetTotalPendingFees()
        {
            return _context.FeeRecords.Where(f => f.PaymentStatus != "Paid").Sum(f => f.RemainingBalance);
        }

        public decimal GetTodayCollection()
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Date == DateTime.Now.Date)
                .Sum(p => p.AmountPaid);
        }

        public decimal GetMonthlyCollection(int month, int year)
        {
            return _context.Payments
                .Where(p => p.PaymentDate.Month == month && p.PaymentDate.Year == year)
                .Sum(p => p.AmountPaid);
        }
    }
}
