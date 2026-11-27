using System.Threading.Tasks;
using KooliProjekt.Application.Features.Invoices;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers;

public class InvoicesController : AdminApiBaseController
{
    private readonly IMediator _mediator;
    public InvoicesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetInvoiceListQuery query) => Result(await _mediator.Send(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetInvoiceQuery { Id = id }));
    }

    [HttpPost("Save")]
    public async Task<IActionResult> Save([FromBody] SaveInvoiceCommand command) => Result(await _mediator.Send(command));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Result(await _mediator.Send(new DeleteInvoiceCommand { Id = id }));
}
