using Bank.Application.Abstractions;
using Bank.Application.DTOs;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Accounts.Queries
{
    public record GetAllAccountsQuery() : IQuery<Result<IEnumerable<AccountDto>>>;
}
