using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Bank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : Controller
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public AccountController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetAccountByIdQuery, Result<AccountDto>>(
                new GetAccountByIdQuery(id), cancellationToken);

            return result.Success ? Ok(result) : NotFound(result.Error);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _queryDispatcher.Dispatch<GetAllAccountsQuery, Result<IEnumerable<AccountDto>>>(
                new GetAllAccountsQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
        {
            var result = await _commandDispatcher.Dispatch<CreateAccountCommand, Result<Guid>>(command, cancellationToken);
            return result.Success ? Ok(result) : BadRequest(result.Error);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountCommand command, CancellationToken cancellationToken)
        {
            if (id != command.IdAccount) return BadRequest("Id mismatch");

            var result = await _commandDispatcher.Dispatch<UpdateAccountCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok() : NotFound(result.Error);
        }

        [HttpPatch("{id:guid}/state")]
        public async Task<IActionResult> ChangeState(Guid id, [FromBody] bool state, CancellationToken cancellationToken)
        {
            var command = new ChangeAccountStateCommand(id, state);
            var result = await _commandDispatcher.Dispatch<ChangeAccountStateCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok() : NotFound(result.Error);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteAccountCommand(id);
            var result = await _commandDispatcher.Dispatch<DeleteAccountCommand, Result<bool>>(command, cancellationToken);
            return result.Success ? Ok() : NotFound(result.Error);
        }
    }
}
