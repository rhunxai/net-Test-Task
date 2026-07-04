using HrLeaves.Api.Dtos;

namespace HrLeaves.Api.Services;

public interface ILeaveBalanceService
{
    Task<List<LeaveBalanceDto>> GetAllAsync(int? employeeId, int? year);
    Task<SettlementDto> CreateSettlementAsync(CreateSettlementDto dto);
    Task<List<SettlementDto>> GetSettlementsAsync(int? employeeId);
}
