using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly AppDbContext _db;

    public LeaveRequestService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync(int? employeeId, LeaveStatus? status, int? leaveTypeId, DateTime? from, DateTime? to)
    {
        var query = _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(r => r.EmployeeId == employeeId);

        if (status.HasValue)
            query = query.Where(r => r.Status == status);

        if (leaveTypeId.HasValue)
            query = query.Where(r => r.LeaveTypeId == leaveTypeId);

        if (from.HasValue)
            query = query.Where(r => r.EndDate >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(r => r.StartDate <= to.Value.Date);

        var requests = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return requests.Select(ToDto).ToList();
    }

    public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto)
    {
        if (dto.StartDate.Date > dto.EndDate.Date)
            throw new LeaveRequestValidationException("Start date must be on or before the end date.");

        var employee = await _db.Employees.FindAsync(dto.EmployeeId)
            ?? throw new LeaveRequestValidationException("Employee not found.");

        var leaveType = await _db.LeaveTypes.FindAsync(dto.LeaveTypeId)
            ?? throw new LeaveRequestValidationException("Leave type not found.");

        var daysRequested = WorkdayCalculator.CountWeekdays(dto.StartDate, dto.EndDate);

        var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b =>
            b.EmployeeId == dto.EmployeeId && b.LeaveTypeId == dto.LeaveTypeId && b.Year == dto.StartDate.Year)
            ?? throw new LeaveRequestValidationException($"No {leaveType.Name} balance found for {dto.StartDate.Year}.");

        if (daysRequested > balance.RemainingDays)
            throw new LeaveRequestValidationException(
                $"Insufficient leave balance. Requested {daysRequested} day(s) but only {balance.RemainingDays} remaining.");

        var overlapping = await _db.LeaveRequests.AnyAsync(r =>
            r.EmployeeId == dto.EmployeeId &&
            (r.Status == LeaveStatus.Pending || r.Status == LeaveStatus.Approved) &&
            r.StartDate <= dto.EndDate && r.EndDate >= dto.StartDate);

        if (overlapping)
            throw new LeaveRequestValidationException("This request overlaps with an existing leave request.");

        var request = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            DaysRequested = daysRequested,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending
        };

        _db.LeaveRequests.Add(request);
        await _db.SaveChangesAsync();

        request.Employee = employee;
        request.LeaveType = leaveType;
        return ToDto(request);
    }

    public async Task<LeaveRequestDto> ReviewAsync(int leaveRequestId, ReviewLeaveRequestDto dto)
    {
        var request = await _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .FirstOrDefaultAsync(r => r.Id == leaveRequestId)
            ?? throw new LeaveRequestValidationException("Leave request not found.");

        await ApplyReviewAsync(request, dto);
        await _db.SaveChangesAsync();
        return ToDto(request);
    }

    public async Task<List<LeaveRequestDto>> BulkReviewAsync(BulkReviewDto dto)
    {
        var requests = await _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .Where(r => dto.LeaveRequestIds.Contains(r.Id))
            .ToListAsync();

        var updated = new List<LeaveRequestDto>();
        foreach (var request in requests)
        {
            if (request.Status != LeaveStatus.Pending)
                continue;

            await ApplyReviewAsync(request, new ReviewLeaveRequestDto { Approve = dto.Approve, RejectionComment = dto.RejectionComment });
            updated.Add(ToDto(request));
        }

        await _db.SaveChangesAsync();
        return updated;
    }

    public async Task<LeaveRequestDto> CancelAsync(int leaveRequestId)
    {
        var request = await _db.LeaveRequests
            .Include(r => r.Employee)
            .Include(r => r.LeaveType)
            .FirstOrDefaultAsync(r => r.Id == leaveRequestId)
            ?? throw new LeaveRequestValidationException("Leave request not found.");

        if (request.Status is LeaveStatus.Rejected or LeaveStatus.Cancelled)
            throw new LeaveRequestValidationException("This leave request has already been closed.");

        if (request.Status == LeaveStatus.Approved)
        {
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == request.EmployeeId && b.LeaveTypeId == request.LeaveTypeId && b.Year == request.StartDate.Year);

            if (balance != null)
                balance.UsedDays -= request.DaysRequested;
        }

        request.Status = LeaveStatus.Cancelled;
        await _db.SaveChangesAsync();
        return ToDto(request);
    }

    private async Task ApplyReviewAsync(LeaveRequest request, ReviewLeaveRequestDto dto)
    {
        if (request.Status != LeaveStatus.Pending)
            throw new LeaveRequestValidationException("Only pending requests can be approved or rejected.");

        if (dto.Approve)
        {
            var balance = await _db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == request.EmployeeId && b.LeaveTypeId == request.LeaveTypeId && b.Year == request.StartDate.Year)
                ?? throw new LeaveRequestValidationException("No matching leave balance found.");

            if (request.DaysRequested > balance.RemainingDays)
                throw new LeaveRequestValidationException("Insufficient leave balance to approve this request.");

            balance.UsedDays += request.DaysRequested;
            request.Status = LeaveStatus.Approved;
        }
        else
        {
            request.Status = LeaveStatus.Rejected;
            request.RejectionComment = dto.RejectionComment;
        }
    }

    private static LeaveRequestDto ToDto(LeaveRequest r) => new()
    {
        Id = r.Id,
        EmployeeId = r.EmployeeId,
        EmployeeName = r.Employee?.FullName ?? string.Empty,
        LeaveTypeId = r.LeaveTypeId,
        LeaveTypeName = r.LeaveType?.Name ?? string.Empty,
        StartDate = r.StartDate,
        EndDate = r.EndDate,
        DaysRequested = r.DaysRequested,
        Reason = r.Reason,
        Status = r.Status,
        RejectionComment = r.RejectionComment,
        CreatedAt = r.CreatedAt
    };
}
