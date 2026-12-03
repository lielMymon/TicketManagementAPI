using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Api.Models;

namespace Api.Controllers;

[ApiController]
[Route("api/ticket-events")]
public class TicketEventsController : ControllerBase
{
    private readonly TicketEventService _service;

    public TicketEventsController(TicketEventService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Post(TicketEventRequest request)
    {
        var result = await _service.AddTicket(request);
        return StatusCode(result.Code, result.Result);
    }

    [HttpGet("{TicketId}")]
    public async Task<IActionResult> Get(String TicketId)
    {
        var result = await _service.GetTicketById(TicketId);
        return StatusCode(result.Code, result.Result);
    }
}