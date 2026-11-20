using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Customers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public CustomersController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<ActionResult<List<Customer>>> Get()
        {
            return Ok(await _mediator.Send(new GetCustomerListQuery()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Customer>> Get(int id)
        {
            if (id <= 0) return NotFound();
            var customer = await _mediator.Send(new GetCustomerQuery { Id = id });
            return customer == null ? NotFound() : Ok(customer);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] SaveCustomerCommand command)
        {
            return Result(await _mediator.Send(command));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Result(await _mediator.Send(new DeleteCustomerCommand { Id = id }));
        }
    }
}
