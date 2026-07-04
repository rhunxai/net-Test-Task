using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;

namespace HrLeaves.Api.Services;

public interface ILeaveRequestService
{
    Task<List<LeaveRequestDto>> GetAllAsync(int? employeeId, LeaveStatus? status, int? leaveTypeId, DateTime? from, DateTime? to);
    Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto);
    Task<LeaveRequestDto> ReviewAsync(int leaveRequestId, ReviewLeaveRequestDto dto);
    Task<List<LeaveRequestDto>> BulkReviewAsync(BulkReviewDto dto);
    Task<LeaveRequestDto> CancelAsync(int leaveRequestId);
}
