using Bank.Application.Abstractions;
using Bank.Domain.Common;
using Bank.Domain.Entities;

namespace Bank.Application.CQRS.Tansactions.Commands
{
    public record CreateTransactionCommand(
        TransactionType TransactionType,
        decimal Value,
        Guid IdAccount
    ) : ICommand<Result<Guid>>;
}
