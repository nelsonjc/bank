using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Accounts.Commands
{
    public record ChangeAccountStateCommand(Guid Id, bool State) : ICommand<Result<bool>>;
}
