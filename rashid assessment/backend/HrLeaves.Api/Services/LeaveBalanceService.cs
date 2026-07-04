using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Services;

public class LeaveBalanceService : ILeaveBalanceService
{
    private readonly AppDbContext _db;

    public LeaveBalanceService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LeaveBalanceDto>> GetAllAsync(int? employeeId, int? year)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;

        var query = _db.LeaveBalances
            .Include(b => b.Employee)
            .Include(b => b.LeaveType)
            .Where(b => b.Year == targetYear)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(b => b.EmployeeId == employeeId);

        var balances = await query.ToListAsync();

        return balances.Select(b => new LeaveBalanceDto
        {
            Id = b.Id,
            EmployeeId = b.EmployeeId,
            EmployeeName = b.Employee?.FullName ?? string.Empty,
            LeaveTypeId = b.LeaveTypeId,
            LeaveTypeName = b.LeaveType?.Name ?? string.Empty,
            Year = b.Year,
            AllocatedDays = b.AllocatedDays,
            UsedDays = b.UsedDays,
            RemainingDays = b.RemainingDays,
            AccruedToDate = b.LeaveType != null && b.LeaveType.IsAccrued
                ? CalculateAccruedDays(b.Employee!.HireDate, b.LeaveType.AccrualRatePerMonth, targetYear)
                : null
        }).ToList();
    }

    public async Task<SettlementDto> CreateSettlementAsync(CreateSettlementDto dto)
    {
        var employee = await _db.Employees.FindAsync(dto.EmployeeId)
            ?? throw new LeaveRequestValidationException("Employee not found.");

        var leaveType = await _db.LeaveTypes.FindAsync(dto.LeaveTypeId)
            ?? throw new LeaveRequestValidationException("Leave type not found.");

        var year = DateTime.UtcNow.Year;
        var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b =>
            b.EmployeeId == dto.EmployeeId && b.LeaveTypeId == dto.LeaveTypeId && b.Year == year);

        if (balance == null)
        {
            balance = new LeaveBalance
            {
                EmployeeId = dto.EmployeeId,
                LeaveTypeId = dto.LeaveTypeId,
                Year = year,
                AllocatedDays = 0,
                UsedDays = 0
            };
            _db.LeaveBalances.Add(balance);
        }

        balance.AllocatedDays += dto.AdjustmentDays;

        var settlement = new LeaveSettlement
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            AdjustmentDays = dto.AdjustmentDays,
            Reason = dto.Reason
        };

        _db.LeaveSettlements.Add(settlement);
        await _db.SaveChangesAsync();

        return new SettlementDto
        {
            Id = settlement.Id,
            EmployeeId = employee.Id,
            EmployeeName = employee.FullName,
            LeaveTypeId = leaveType.Id,
            LeaveTypeName = leaveType.Name,
            AdjustmentDays = settlement.AdjustmentDays,
            Reason = settlement.Reason,
            CreatedAt = settlement.CreatedAt
        };
    }

    public async Task<List<SettlementDto>> GetSettlementsAsync(int? employeeId)
    {
        var query = _db.LeaveSettlements
            .Include(s => s.Employee)
            .Include(s => s.LeaveType)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(s => s.EmployeeId == employeeId);

        var settlements = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();

        return settlements.Select(s => new SettlementDto
        {
            Id = s.Id,
            EmployeeId = s.EmployeeId,
            EmployeeName = s.Employee?.FullName ?? string.Empty,
            LeaveTypeId = s.LeaveTypeId,
            LeaveTypeName = s.LeaveType?.Name ?? string.Empty,
            AdjustmentDays = s.AdjustmentDays,
            Reason = s.Reason,
            CreatedAt = s.CreatedAt
        }).ToList();
    }

    private static decimal CalculateAccruedDays(DateTime hireDate, decimal ratePerMonth, int year)
    {
        var yearStart = new DateTime(year, 1, 1);
        var start = hireDate > yearStart ? hireDate : yearStart;

        var now = DateTime.UtcNow.Date;
        var end = year == now.Year ? now : new DateTime(year, 12, 31);

        if (start > end)
            return 0;

        var months = ((end.Year - start.Year) * 12) + end.Month - start.Month;
        if (end.Day < start.Day)
            months--;

        months = Math.Max(months, 0);
        return Math.Round(months * ratePerMonth, 2);
    }
}
