using System.Threading.Tasks;
using KooliProjekt.Application.Features.Registrations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class RegistrationsController : AdminApiBaseController
{
    private readonly IMediator _mediator;
    public RegistrationsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetRegistrationListQuery query) => Result(await _mediator.Send(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetRegistrationQuery { Id = id }));
    }

    [HttpPost("Save")]
    public async Task<IActionResult> Save([FromBody] SaveRegistrationCommand command) => Result(await _mediator.Send(command));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Result(await _mediator.Send(new DeleteRegistrationCommand { Id = id }));
}
