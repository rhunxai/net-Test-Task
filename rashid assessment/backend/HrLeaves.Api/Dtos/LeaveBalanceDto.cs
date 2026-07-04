namespace HrLeaves.Api.Dtos;

public class LeaveBalanceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal AllocatedDays { get; set; }
    public decimal UsedDays { get; set; }
    public decimal RemainingDays { get; set; }

    // computed from HireDate + AccrualRatePerMonth, only set when the leave type is accrued
    public decimal? AccruedToDate { get; set; }
}
