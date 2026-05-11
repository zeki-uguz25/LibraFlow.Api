using LibraFlow.Application.Handlers.Authors;
using LibraFlow.Application.Handlers.Authors.Commands;
using LibraFlow.Application.Handlers.Authors.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenCrafter.Core.Security;

namespace LibraFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Permission(AuthorPermissions.Get)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAuthorQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    [Permission(AuthorPermissions.Get)]
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListAuthorQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [Permission(AuthorPermissions.Create)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAuthorCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [Permission(AuthorPermissions.Update)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateAuthorCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [Permission(AuthorPermissions.Delete)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAuthorCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
