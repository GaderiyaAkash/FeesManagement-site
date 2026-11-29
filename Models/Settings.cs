using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FeesManagementSystem.Models
{
    public class Settings
    {
        [Key]
        public int SettingsId { get; set; }

        [Required]
        [StringLength(100)]
        public string TuitionClassName { get; set; } = "RPA Tuition Classes";

        [StringLength(500)]
        public string? LogoPath { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        public string? EmailAddress { get; set; }

        [Required]
        [StringLength(20)]
        public string AcademicYear { get; set; } = "2024-2025";

        public int MonthlyFeeDueDay { get; set; } = 10;

        [Required]
        [StringLength(10)]
        public string ReceiptNumberPrefix { get; set; } = "RPA";

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "₹";

        [StringLength(500)]
        public string? WhatsAppMessageTemplate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }
    }
}
