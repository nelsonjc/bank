using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Tansactions.Commands
{
    public record DeleteTransactionCommand(Guid IdTransaction) : ICommand<Result<bool>>;

}
