using Bank.Application.Abstractions;
using Bank.Application.DTOs;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Tansactions.Queries
{
    public record GetTransactionByIdQuery(Guid IdTransaction) : IQuery<Result<TransactionDto>>;
}
