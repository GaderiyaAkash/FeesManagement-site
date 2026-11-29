using FeesManagementSystem.Models;

namespace FeesManagementSystem.Services
{
    public interface IFeeService
    {
        IEnumerable<FeeRecord> GetAllFeeRecords();
        FeeRecord? GetFeeRecordById(int feeRecordId);
        IEnumerable<FeeRecord> GetFeeRecordsByStudent(int studentId);
        IEnumerable<FeeRecord> GetPendingFeeRecords();
        IEnumerable<FeeRecord> GetOverdueFeeRecords();
        bool CreateFeeRecord(FeeRecord feeRecord);
        bool UpdateFeeRecord(FeeRecord feeRecord);
        decimal GetTotalFeesCollected();
        decimal GetTotalPendingFees();
        decimal GetTodayCollection();
        decimal GetMonthlyCollection(int month, int year);
    }
}
