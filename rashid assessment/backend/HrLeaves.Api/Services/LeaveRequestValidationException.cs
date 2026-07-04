namespace HrLeaves.Api.Services;

// thrown for business rule violations (bad dates, insufficient balance, overlap)
// so the controller can turn it into a 400 with the message as-is
public class LeaveRequestValidationException : Exception
{
    public LeaveRequestValidationException(string message) : base(message) { }
}
