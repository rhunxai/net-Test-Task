using HrLeaves.Api.Dtos;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leavebalances")]
public class LeaveBalancesController : ControllerBase
{
    private readonly ILeaveBalanceService _balances;

    public LeaveBalancesController(ILeaveBalanceService balances)
    {
        _balances = balances;
    }

    /// <summary>Returns leave balances, optionally filtered by employee and year. Defaults to the current year.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveBalanceDto>), 200)]
    public async Task<ActionResult<List<LeaveBalanceDto>>> GetAll([FromQuery] int? employeeId, [FromQuery] int? year)
    {
        var balances = await _balances.GetAllAsync(employeeId, year);
        return Ok(balances);
    }
}
