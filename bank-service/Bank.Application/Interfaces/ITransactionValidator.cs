using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Domain.Common;
using Bank.Domain.Entities;

namespace Bank.Application.Interfaces
{
    public interface ITransactionValidator
    {
        Result<decimal> ValidateAsync(CreateTransactionCommand command, IEnumerable<Transaction> transactions, CancellationToken cancellationToken);
        Result<decimal> ValidateUpdateAsync(UpdateTransactionCommand command, IEnumerable<Transaction> transactions, CancellationToken cancellationToken);
    }
}
