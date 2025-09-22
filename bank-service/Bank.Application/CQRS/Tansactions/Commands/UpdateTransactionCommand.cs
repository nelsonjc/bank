using Bank.Application.Abstractions;
using Bank.Domain.Common;
using Bank.Domain.Entities;

namespace Bank.Application.CQRS.Tansactions.Commands
{
    public record UpdateTransactionCommand(
        Guid IdAccount,
        Guid IdTransaction,
        TransactionType TransactionType,
        decimal Value
    ) : ICommand<Result<bool>>;
}
