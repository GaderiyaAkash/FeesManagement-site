using FeesManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace FeesManagementSystem.Data
{
    public static class ApplicationDbContextSeed
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Seed default teacher if none exists
            if (!context.Teachers.Any())
            {
                var teacher = new Teacher
                {
                    Username = "admin",
                    Email = "admin@rpatuition.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FullName = "RPA Teacher",
                    MobileNumber = "9876543210",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                context.Teachers.Add(teacher);
                context.SaveChanges();
            }

            // Seed default settings if none exists
            if (!context.Settings.Any())
            {
                var settings = new Settings
                {
                    TuitionClassName = "RPA Tuition Classes",
                    AcademicYear = "2024-2025",
                    MonthlyFeeDueDay = 10,
                    ReceiptNumberPrefix = "RPA",
                    Currency = "₹",
                    WhatsAppMessageTemplate = "Dear Parent, this is a reminder from RPA Tuition Classes that your child's tuition fees are pending. Please complete the payment at your earliest convenience. Thank you.",
                    CreatedAt = DateTime.Now
                };
                context.Settings.Add(settings);
                context.SaveChanges();
            }

            // Seed sample classes
            // Add Jr.Kg if it doesn't exist
            if (!context.Classes.Any(c => c.ClassName == "Jr.Kg"))
            {
                context.Classes.Add(new Class
                {
                    ClassName = "Jr.Kg",
                    Subject = "All Subjects",
                    MonthlyFees = 800,
                    StudentCount = 0,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                });
            }
            
            // Add Sr.Kg if it doesn't exist
            if (!context.Classes.Any(c => c.ClassName == "Sr.Kg"))
            {
                context.Classes.Add(new Class
                {
                    ClassName = "Sr.Kg",
                    Subject = "All Subjects",
                    MonthlyFees = 900,
                    StudentCount = 0,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                });
            }
            
            // Add classes 1-12 if they don't exist
            for (int i = 1; i <= 12; i++)
            {
                if (!context.Classes.Any(c => c.ClassName == i.ToString()))
                {
                    context.Classes.Add(new Class
                    {
                        ClassName = i.ToString(),
                        Subject = "All Subjects",
                        MonthlyFees = 1000 + (i * 100),
                        StudentCount = 0,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    });
                }
            }
            context.SaveChanges();
        }
    }
}
