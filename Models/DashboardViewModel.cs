namespace FeesManagementSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalFeesCollected { get; set; }
        public decimal PendingFees { get; set; }
        public decimal TodayCollection { get; set; }
        public decimal MonthlyCollection { get; set; }
        public List<Payment> RecentPayments { get; set; } = new List<Payment>();
        public List<Student> RecentAdmissions { get; set; } = new List<Student>();
        public List<FeeRecord> UpcomingDueDates { get; set; } = new List<FeeRecord>();
    }
}
