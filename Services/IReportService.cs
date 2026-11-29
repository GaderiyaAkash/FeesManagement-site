using FeesManagementSystem.Models;

namespace FeesManagementSystem.Services
{
    public interface IReportService
    {
        decimal GetDailyCollection(DateTime date);
        decimal GetWeeklyCollection(DateTime startDate, DateTime endDate);
        decimal GetMonthlyCollection(int month, int year);
        decimal GetYearlyCollection(int year);
        IEnumerable<Student> GetAllStudents();
        IEnumerable<Student> GetStudentsByClass(string standard);
        IEnumerable<FeeRecord> GetPendingFees();
        Dictionary<string, decimal> GetPaymentMethodReport(DateTime startDate, DateTime endDate);
        byte[] GenerateExcelReport(string reportType, object data);
    }
}
