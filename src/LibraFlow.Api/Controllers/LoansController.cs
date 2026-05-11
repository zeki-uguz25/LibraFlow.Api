using LibraFlow.Application.Handlers.Loans;
using LibraFlow.Application.Handlers.Loans.Commands;
using LibraFlow.Application.Handlers.Loans.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenCrafter.Core.Security;

namespace LibraFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly IMediator _mediator;

    public LoansController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Permission(LoanPermissions.Get)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLoanQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    [Permission(LoanPermissions.GetAll)]
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListLoanQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [Permission(LoanPermissions.GetAll)]
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue([FromQuery] GetOverdueLoansQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [Permission(LoanPermissions.Create)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLoanCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [Permission(LoanPermissions.Return)]
    [HttpPut("{id:int}/return")]
    public async Task<IActionResult> Return([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ReturnLoanCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
