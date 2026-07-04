using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveSettlement> LeaveSettlements => Set<LeaveSettlement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LeaveRequest>()
            .Property(r => r.DaysRequested)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<LeaveBalance>()
            .Property(b => b.AllocatedDays)
            .HasColumnType("decimal(5,2)");
        modelBuilder.Entity<LeaveBalance>()
            .Property(b => b.UsedDays)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<LeaveType>()
            .Property(t => t.AccrualRatePerMonth)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<LeaveSettlement>()
            .Property(s => s.AdjustmentDays)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<LeaveBalance>()
            .HasIndex(b => new { b.EmployeeId, b.LeaveTypeId, b.Year })
            .IsUnique();

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(r => r.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(r => r.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(r => r.LeaveType)
            .WithMany()
            .HasForeignKey(r => r.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveBalance>()
            .HasOne(b => b.Employee)
            .WithMany(e => e.LeaveBalances)
            .HasForeignKey(b => b.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveBalance>()
            .HasOne(b => b.LeaveType)
            .WithMany()
            .HasForeignKey(b => b.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveSettlement>()
            .HasOne(s => s.Employee)
            .WithMany()
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveSettlement>()
            .HasOne(s => s.LeaveType)
            .WithMany()
            .HasForeignKey(s => s.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var hireDate = new DateTime(2022, 1, 10, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FullName = "Ayesha Khan", Email = "ayesha.khan@company.com", HireDate = hireDate },
            new Employee { Id = 2, FullName = "Bilal Ahmed", Email = "bilal.ahmed@company.com", HireDate = new DateTime(2023, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 3, FullName = "Sara Malik", Email = "sara.malik@company.com", HireDate = new DateTime(2021, 3, 15, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType { Id = 1, Name = "Vacation", DefaultDaysPerYear = 15, IsAccrued = true, AccrualRatePerMonth = 1.25m },
            new LeaveType { Id = 2, Name = "Sick", DefaultDaysPerYear = 10, IsAccrued = false, AccrualRatePerMonth = 0 },
            new LeaveType { Id = 3, Name = "Maternity", DefaultDaysPerYear = 90, IsAccrued = false, AccrualRatePerMonth = 0 },
            new LeaveType { Id = 4, Name = "Casual", DefaultDaysPerYear = 8, IsAccrued = false, AccrualRatePerMonth = 0 }
        );

        var year = DateTime.UtcNow.Year;
        var balanceId = 1;
        var balances = new List<LeaveBalance>();
        foreach (var employeeId in new[] { 1, 2, 3 })
        {
            foreach (var (typeId, days) in new[] { (1, 15m), (2, 10m), (3, 90m), (4, 8m) })
            {
                balances.Add(new LeaveBalance
                {
                    Id = balanceId++,
                    EmployeeId = employeeId,
                    LeaveTypeId = typeId,
                    Year = year,
                    AllocatedDays = days,
                    UsedDays = 0
                });
            }
        }

        modelBuilder.Entity<LeaveBalance>().HasData(balances);
    }
}
