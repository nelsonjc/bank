using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.CQRS.Tansactions.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Bank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : Controller
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public TransactionController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetTransactionByIdQuery, Result<TransactionDto>>(
                new GetTransactionByIdQuery(id), cancellationToken);

            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetAllTransactionsQuery, Result<IEnumerable<TransactionDto>>>(
                new GetAllTransactionsQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionCommand command, CancellationToken cancellationToken)
        {
            var result = await _commandDispatcher.Dispatch<CreateTransactionCommand, Result<Guid>>(command, cancellationToken);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTransactionCommand command, CancellationToken cancellationToken)
        {
            if (id != command.IdTransaction) return BadRequest("Id mismatch");

            var result = await _commandDispatcher.Dispatch<UpdateTransactionCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPatch("{id:guid}/state")]
        public async Task<IActionResult> ChangeState(Guid id, [FromBody] bool state, CancellationToken cancellationToken)
        {
            var command = new ChangeTransactionStateCommand(id, state);
            var result = await _commandDispatcher.Dispatch<ChangeTransactionStateCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteTransactionCommand(id);
            var result = await _commandDispatcher.Dispatch<DeleteTransactionCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}
