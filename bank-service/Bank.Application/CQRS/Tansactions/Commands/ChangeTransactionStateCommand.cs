using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Tansactions.Commands
{
    public record ChangeTransactionStateCommand(Guid Id, bool State) : ICommand<Result<bool>>;

}
