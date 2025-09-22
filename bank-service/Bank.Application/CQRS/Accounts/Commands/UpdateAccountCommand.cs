using Bank.Application.Abstractions;
using Bank.Domain.Common;
using Bank.Domain.Entities;

namespace Bank.Application.CQRS.Accounts.Commands
{
    public record UpdateAccountCommand(Guid IdAccount, Guid IdCustomer, string Number, AccountType AccountType, decimal OpeningBalance, bool State) : ICommand<Result<bool>>;
}
