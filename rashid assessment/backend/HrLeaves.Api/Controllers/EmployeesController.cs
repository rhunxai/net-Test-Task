using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Returns every employee. There's no auth in this build, so any employee can be picked from the dashboard.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeDto>), 200)]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        var employees = await _db.Employees
            .Select(e => new EmployeeDto { Id = e.Id, FullName = e.FullName, Email = e.Email, HireDate = e.HireDate })
            .ToListAsync();

        return Ok(employees);
    }
}
