using LibraFlow.Application.Handlers.Fines;
using LibraFlow.Application.Handlers.Fines.Commands;
using LibraFlow.Application.Handlers.Fines.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenCrafter.Core.Security;

namespace LibraFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/fines")]
public class FinesController : ControllerBase
{
    private readonly IMediator _mediator;

    public FinesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Permission(FinePermissions.Get)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetFineQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    [Permission(FinePermissions.GetAll)]
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListFineQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [Permission(FinePermissions.Pay)]
    [HttpPut("{id:int}/pay")]
    public async Task<IActionResult> Pay([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new PayFineCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
