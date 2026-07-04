namespace HrLeaves.Api.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public List<LeaveRequest> LeaveRequests { get; set; } = new();
    public List<LeaveBalance> LeaveBalances { get; set; } = new();
}
