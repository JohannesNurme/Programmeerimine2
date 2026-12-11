using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class PublicController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public PublicController(IMediator mediator) => _mediator = mediator;

    [HttpGet("events")]
    public async Task<IActionResult> ListAvailableEvents([FromQuery] ListPublicEventsQuery query)
        => Result(await _mediator.Send(query));

    [HttpGet("events/{id:int}")]
    public async Task<IActionResult> GetEvent(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetPublicEventQuery { Id = id }));
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
        => Result(await _mediator.Send(new GetMyProfileQuery()));

    [HttpPut("me")]
    public async Task<IActionResult> SaveMyProfile([FromBody] SaveMyProfileCommand command)
        => Result(await _mediator.Send(command));

    [HttpGet("me/registrations")]
    public async Task<IActionResult> ListMyRegistrations([FromQuery] ListMyRegistrationsQuery query)
        => Result(await _mediator.Send(query));

    [HttpPost("me/registrations/{eventId:int}")]
    public async Task<IActionResult> RegisterForEvent(int eventId)
    {
        var result = await _mediator.Send(new RegisterForEventCommand { EventId = eventId });
        return Result(result);
    }

    [HttpDelete("me/registrations/{registrationId:int}")]
    public async Task<IActionResult> CancelMyRegistration(int registrationId)
        => Result(await _mediator.Send(new CancelMyRegistrationCommand { RegistrationId = registrationId }));

    [HttpGet("me/invoices")]
    public async Task<IActionResult> ListMyInvoices([FromQuery] ListMyInvoicesQuery query)
        => Result(await _mediator.Send(query));

    [HttpGet("me/payments")]
    public async Task<IActionResult> ListMyPayments([FromQuery] ListMyPaymentsQuery query)
        => Result(await _mediator.Send(query));
}
