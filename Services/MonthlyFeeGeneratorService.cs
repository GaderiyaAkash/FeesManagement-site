using FeesManagementSystem.Data;
using FeesManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FeesManagementSystem.Services
{
    /// <summary>
    /// Automatically generates monthly fee records for all active students
    /// on the 3rd of every month. If the application starts after the 3rd and
    /// this month's records are missing, they are generated on startup.
    /// </summary>
    public class MonthlyFeeGeneratorService : BackgroundService
    {
        private const int GenerationDay = 3;
        private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(24);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MonthlyFeeGeneratorService> _logger;

        public MonthlyFeeGeneratorService(IServiceScopeFactory scopeFactory, ILogger<MonthlyFeeGeneratorService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await GenerateMonthlyFeesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while generating monthly fee records.");
                }

                await Task.Delay(CheckInterval, stoppingToken);
            }
        }

        private async Task GenerateMonthlyFeesAsync(CancellationToken cancellationToken)
        {
            var now = DateTime.Now;
            if (now.Day < GenerationDay)
            {
                return;
            }

            var feeMonth = now.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            var monthStart = new DateTime(now.Year, now.Month, 1);

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var existingStudentIds = await context.FeeRecords
                .Where(f => f.FeeMonth == feeMonth)
                .Select(f => f.StudentId)
                .ToListAsync(cancellationToken);

            var activeStudents = await context.Students
                .Where(s => s.StudentStatus == "Active" && !existingStudentIds.Contains(s.StudentId))
                .ToListAsync(cancellationToken);

            if (activeStudents.Count == 0)
            {
                return;
            }

            var dueDay = context.Settings.Select(s => s.MonthlyFeeDueDay).FirstOrDefault();
            if (dueDay < 1)
            {
                dueDay = 10;
            }
            var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
            var dueDate = new DateTime(now.Year, now.Month, Math.Min(dueDay, daysInMonth));

            var unpaidBalances = await context.FeeRecords
                .Where(f => f.PaymentStatus != "Paid" && f.CreatedAt < monthStart)
                .GroupBy(f => f.StudentId)
                .Select(g => new { StudentId = g.Key, Balance = g.Sum(f => f.RemainingBalance) })
                .ToListAsync(cancellationToken);
            var balanceByStudent = unpaidBalances.ToDictionary(x => x.StudentId, x => x.Balance);

            foreach (var student in activeStudents)
            {
                var previousBalance = balanceByStudent.TryGetValue(student.StudentId, out var balance) ? balance : 0;
                context.FeeRecords.Add(new FeeRecord
                {
                    StudentId = student.StudentId,
                    FeeMonth = feeMonth,
                    TotalFees = student.MonthlyFees,
                    PreviousBalance = previousBalance,
                    PaidAmount = 0,
                    RemainingBalance = student.MonthlyFees + previousBalance,
                    PaymentStatus = "Pending",
                    DueDate = dueDate,
                    CreatedAt = DateTime.Now
                });
            }

            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Generated {Count} fee records for {Month}.", activeStudents.Count, feeMonth);
        }
    }
}
