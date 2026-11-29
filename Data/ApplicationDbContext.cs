using FeesManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FeesManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<FeeRecord> FeeRecords { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<Settings> Settings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student - FeeRecord relationship
            modelBuilder.Entity<Student>()
                .HasMany(s => s.FeeRecords)
                .WithOne(f => f.Student)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Student - Payment relationship
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Payments)
                .WithOne(p => p.Student)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FeeRecord - Payment relationship
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.FeeRecord)
                .WithMany()
                .HasForeignKey(p => p.FeeRecordId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Payment - Receipt relationship
            modelBuilder.Entity<Receipt>()
                .HasOne(r => r.Payment)
                .WithMany()
                .HasForeignKey(r => r.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed default settings
            modelBuilder.Entity<Settings>().HasData(
                new Settings
                {
                    SettingsId = 1,
                    TuitionClassName = "RPA Tuition Classes",
                    AcademicYear = "2024-2025",
                    MonthlyFeeDueDay = 10,
                    ReceiptNumberPrefix = "RPA",
                    Currency = "₹",
                    WhatsAppMessageTemplate = "Dear Parent, this is a reminder from RPA Tuition Classes that your child's tuition fees are pending. Please complete the payment at your earliest convenience. Thank you."
                }
            );
        }
    }
}
