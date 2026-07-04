using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leavetypes")]
public class LeaveTypesController : ControllerBase
{
    private readonly AppDbContext _db;

    public LeaveTypesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Lists all leave types (Vacation, Sick, Maternity, etc.).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveTypeDto>), 200)]
    public async Task<ActionResult<List<LeaveTypeDto>>> GetAll()
    {
        var types = await _db.LeaveTypes.Select(t => ToDto(t)).ToListAsync();
        return Ok(types);
    }

    /// <summary>Creates a new leave type. Used by HR to add custom types with configurable defaults.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LeaveTypeDto), 201)]
    public async Task<ActionResult<LeaveTypeDto>> Create(SaveLeaveTypeDto dto)
    {
        var leaveType = new LeaveType
        {
            Name = dto.Name,
            DefaultDaysPerYear = dto.DefaultDaysPerYear,
            IsAccrued = dto.IsAccrued,
            AccrualRatePerMonth = dto.AccrualRatePerMonth
        };

        _db.LeaveTypes.Add(leaveType);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = leaveType.Id }, ToDto(leaveType));
    }

    /// <summary>Updates an existing leave type, e.g. toggling IsAccrued or changing its default day count.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LeaveTypeDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<LeaveTypeDto>> Update(int id, SaveLeaveTypeDto dto)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id);
        if (leaveType == null)
            return NotFound();

        leaveType.Name = dto.Name;
        leaveType.DefaultDaysPerYear = dto.DefaultDaysPerYear;
        leaveType.IsAccrued = dto.IsAccrued;
        leaveType.AccrualRatePerMonth = dto.AccrualRatePerMonth;

        await _db.SaveChangesAsync();
        return Ok(ToDto(leaveType));
    }

    private static LeaveTypeDto ToDto(LeaveType t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        DefaultDaysPerYear = t.DefaultDaysPerYear,
        IsAccrued = t.IsAccrued,
        AccrualRatePerMonth = t.AccrualRatePerMonth
    };
}
