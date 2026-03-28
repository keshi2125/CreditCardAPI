using Microsoft.AspNetCore.Mvc;
using CreditCardAPI.Services;
using CreditCardAPI.DTOs;
using CreditCardAPI.Data;

namespace CreditCardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationController : ControllerBase
{
    private readonly ApplicationService _service;
    private readonly CreditCardDbContext _context;

    public ApplicationController(ApplicationService service, CreditCardDbContext context)
    {
        _service = service;
        _context = context;
    }

    [HttpPost("apply")]
    public IActionResult Apply([FromBody] ApplicationRequestDto dto)
    {
        try
        {
            var appNumber = _service.Apply(dto);
            return Ok(new { ApplicationNumber = appNumber });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpGet("status/{appNumber}")]
    public IActionResult Status(Guid appNumber)
    {
        var app = _context.CreditCardApplications
            .FirstOrDefault(a => a.ApplicationNumber == appNumber);

        if (app == null) return NotFound();

        //return Ok(new { app.Status });
        return Ok(new
        {
            status = app.Status,
            creditLimit = app.CreditLimit
        });
    }
}
