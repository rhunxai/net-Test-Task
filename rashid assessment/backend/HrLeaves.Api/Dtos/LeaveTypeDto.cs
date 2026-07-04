namespace HrLeaves.Api.Dtos;

public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DefaultDaysPerYear { get; set; }
    public bool IsAccrued { get; set; }
    public decimal AccrualRatePerMonth { get; set; }
}

public class SaveLeaveTypeDto
{
    public string Name { get; set; } = string.Empty;
    public int DefaultDaysPerYear { get; set; }
    public bool IsAccrued { get; set; }
    public decimal AccrualRatePerMonth { get; set; }
}
