using System.Text;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leaverequests")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService _leaveRequests;

    public LeaveRequestsController(ILeaveRequestService leaveRequests)
    {
        _leaveRequests = leaveRequests;
    }

    /// <summary>Lists leave requests, optionally filtered by employee, status, leave type and date range.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), 200)]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetAll(
        [FromQuery] int? employeeId,
        [FromQuery] LeaveStatus? status,
        [FromQuery] int? leaveTypeId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var requests = await _leaveRequests.GetAllAsync(employeeId, status, leaveTypeId, from, to);
        return Ok(requests);
    }

    /// <summary>Downloads the (optionally filtered) leave request list as a CSV file.</summary>
    [HttpGet("export")]
    [Produces("text/csv")]
    public async Task<IActionResult> Export(
        [FromQuery] int? employeeId,
        [FromQuery] LeaveStatus? status,
        [FromQuery] int? leaveTypeId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var requests = await _leaveRequests.GetAllAsync(employeeId, status, leaveTypeId, from, to);

        var csv = new StringBuilder();
        csv.AppendLine("Employee,LeaveType,StartDate,EndDate,Days,Status,Reason");
        foreach (var r in requests)
        {
            csv.AppendLine($"{r.EmployeeName},{r.LeaveTypeName},{r.StartDate:yyyy-MM-dd},{r.EndDate:yyyy-MM-dd},{r.DaysRequested},{r.Status},\"{r.Reason.Replace("\"", "\"\"")}\"");
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", "leave-requests.csv");
    }

    /// <summary>
    /// Submits a new leave request. Validates the date range, checks the employee's remaining
    /// balance for the requested leave type, and rejects overlapping pending/approved requests.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LeaveRequestDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<LeaveRequestDto>> Create(CreateLeaveRequestDto dto)
    {
        try
        {
            var created = await _leaveRequests.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        catch (LeaveRequestValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Approves or rejects a single pending request. Approving deducts the days from the employee's balance.</summary>
    [HttpPost("{id:int}/review")]
    [ProducesResponseType(typeof(LeaveRequestDto), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<LeaveRequestDto>> Review(int id, ReviewLeaveRequestDto dto)
    {
        try
        {
            var updated = await _leaveRequests.ReviewAsync(id, dto);
            return Ok(updated);
        }
        catch (LeaveRequestValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Approves or rejects several pending requests at once. Requests that are no longer pending are skipped.</summary>
    [HttpPost("bulk-review")]
    [ProducesResponseType(typeof(List<LeaveRequestDto>), 200)]
    public async Task<ActionResult<List<LeaveRequestDto>>> BulkReview(BulkReviewDto dto)
    {
        var updated = await _leaveRequests.BulkReviewAsync(dto);
        return Ok(updated);
    }

    /// <summary>Cancels a pending or approved request. If it was already approved, the used days are added back to the balance.</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(LeaveRequestDto), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<LeaveRequestDto>> Cancel(int id)
    {
        try
        {
            var updated = await _leaveRequests.CancelAsync(id);
            return Ok(updated);
        }
        catch (LeaveRequestValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
