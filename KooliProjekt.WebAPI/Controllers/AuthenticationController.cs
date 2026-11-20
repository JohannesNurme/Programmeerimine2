using KooliProjekt.Application.Features.SystemUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers;

[AllowAnonymous]
[Route("api/[controller]")]
public class AuthenticationController : ApiControllerBase
{
    private readonly IMediator _mediator;
    public AuthenticationController(IMediator mediator) => _mediator = mediator;

    [HttpPost("authenticate")]
    public async Task<IActionResult> Authenticate([FromBody] AuthenticateCommand command)
        => Result(await _mediator.Send(command));
}
