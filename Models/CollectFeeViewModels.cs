using System.ComponentModel.DataAnnotations;

namespace FeesManagementSystem.Models
{
    public class CollectFeeViewModel
    {
        public Student Student { get; set; } = null!;
        public List<FeeRecord> PendingFees { get; set; } = new List<FeeRecord>();
        public decimal TotalPaid { get; set; }
        public decimal TotalPending { get; set; }
    }

    public class PaymentViewModel
    {
        public int StudentId { get; set; }
        public int FeeRecordId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string FeeMonth { get; set; } = string.Empty;
        public decimal TotalFees { get; set; }
        public decimal PreviousBalance { get; set; }
        public decimal Discount { get; set; }
        public decimal RemainingBalance { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal AmountPaid { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        public List<string> PaymentMethods { get; set; } = new List<string>();
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
    }
}
