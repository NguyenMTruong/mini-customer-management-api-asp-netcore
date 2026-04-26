using CustomerManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _service;

    public CustomersController(CustomerService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var customers = _service.GetAll()
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Email,
                c.Type,
                c.JoinYear,
                c.TotalSpent,
                Status = _service.GetStatus(c.TotalSpent)
            });

        return Ok(customers);
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        return Ok(_service.GetStats());
    }
}
