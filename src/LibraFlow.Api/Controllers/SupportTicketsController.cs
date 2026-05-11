using LibraFlow.Application.Handlers.SupportTickets;
using LibraFlow.Application.Handlers.SupportTickets.Commands;
using LibraFlow.Application.Handlers.SupportTickets.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenCrafter.Core.Security;

namespace LibraFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/support-tickets")]
public class SupportTicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SupportTicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Permission(SupportTicketPermissions.Get)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSupportTicketQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    [Permission(SupportTicketPermissions.GetAll)]
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListSupportTicketQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [Permission(SupportTicketPermissions.Create)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupportTicketCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [Permission(SupportTicketPermissions.UpdateStatus)]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] UpdateSupportTicketStatusCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}
