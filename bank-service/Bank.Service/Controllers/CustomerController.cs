using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Bank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : Controller
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public CustomerController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetCustomerByIdQuery, Result<CustomerDto>>(
                new GetCustomerByIdQuery(id), cancellationToken);

            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetAllCustomersQuery, Result<IEnumerable<CustomerDto>>>(
                new GetAllCustomersQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
        {
            var result = await _commandDispatcher.Dispatch<CreateCustomerCommand, Result<Guid>>(command, cancellationToken);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerCommand command, CancellationToken cancellationToken)
        {
            if (id != command.IdCustomer) return BadRequest("Id mismatch");

            var result = await _commandDispatcher.Dispatch<UpdateCustomerCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPatch("{id:guid}/state")]
        public async Task<IActionResult> ChangeState(Guid id, [FromBody] bool state, CancellationToken cancellationToken)
        {
            var command = new ChangeCustomerStateCommand(id, state);
            var result = await _commandDispatcher.Dispatch<ChangeCustomerStateCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteCustomerCommand(id);
            var result = await _commandDispatcher.Dispatch<DeleteCustomerCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
