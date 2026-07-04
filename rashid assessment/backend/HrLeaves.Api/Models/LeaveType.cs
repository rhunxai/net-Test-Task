namespace HrLeaves.Api.Models;

public class LeaveType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // days granted per year for a new balance
    public int DefaultDaysPerYear { get; set; }

    public bool IsAccrued { get; set; }

    // only relevant when IsAccrued is true, e.g. 1.25 for Vacation
    public decimal AccrualRatePerMonth { get; set; }
}
