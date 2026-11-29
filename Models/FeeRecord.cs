using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FeesManagementSystem.Models
{
    public class FeeRecord
    {
        [Key]
        public int FeeRecordId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [StringLength(20)]
        public string FeeMonth { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalFees { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdmissionFees { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExaminationFees { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal AdditionalCharges { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousBalance { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingBalance { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime DueDate { get; set; }

        public DateTime? PaidDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property. Not posted by the fee form; validating it blocks save.
        [ForeignKey("StudentId")]
        [BindNever]
        [ValidateNever]
        public virtual Student? Student { get; set; }
    }
}
