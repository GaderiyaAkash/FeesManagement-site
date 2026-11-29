using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FeesManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ParentName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(15)]
        public string? AlternateMobileNumber { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? SchoolName { get; set; }

        [Required]
        [StringLength(50)]
        public string Standard { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Subject { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlyFees { get; set; }

        [Required]
        [StringLength(20)]
        public string AcademicYear { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string StudentStatus { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<FeeRecord> FeeRecords { get; set; } = new List<FeeRecord>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
