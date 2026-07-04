using HrLeaves.Api.Models;

namespace HrLeaves.Api.Dtos;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal DaysRequested { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; }
    public string? RejectionComment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateLeaveRequestDto
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ReviewLeaveRequestDto
{
    public bool Approve { get; set; }
    public string? RejectionComment { get; set; }
}

public class BulkReviewDto
{
    public List<int> LeaveRequestIds { get; set; } = new();
    public bool Approve { get; set; }
    public string? RejectionComment { get; set; }
}
