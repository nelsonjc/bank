using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Accounts.Commands
{
    public record DeleteAccountCommand(Guid Id) : ICommand<Result<bool>>;
}
