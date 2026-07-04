using HrLeaves.Api.Dtos;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/settlements")]
public class SettlementsController : ControllerBase
{
    private readonly ILeaveBalanceService _balances;

    public SettlementsController(ILeaveBalanceService balances)
    {
        _balances = balances;
    }

    /// <summary>Lists settlement history, optionally filtered by employee.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<SettlementDto>), 200)]
    public async Task<ActionResult<List<SettlementDto>>> GetAll([FromQuery] int? employeeId)
    {
        var settlements = await _balances.GetSettlementsAsync(employeeId);
        return Ok(settlements);
    }

    /// <summary>Manually adjusts an employee's leave balance, e.g. resetting unused Vacation days at year end.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SettlementDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<SettlementDto>> Create(CreateSettlementDto dto)
    {
        try
        {
            var created = await _balances.CreateSettlementAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        catch (LeaveRequestValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
