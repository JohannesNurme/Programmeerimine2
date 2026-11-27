using System.Threading.Tasks;
using KooliProjekt.Application.Features.SystemUsers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class SystemUsersController : AdminApiBaseController
{
    private readonly IMediator _mediator;
    public SystemUsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetSystemUserListQuery query) => Result(await _mediator.Send(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetSystemUserQuery { Id = id }));
    }

    [HttpPost("Save")]
    public async Task<IActionResult> Save([FromBody] SaveSystemUserCommand command) => Result(await _mediator.Send(command));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Result(await _mediator.Send(new DeleteSystemUserCommand { Id = id }));
}
