using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Customers.Commands
{
    public record ChangeCustomerStateCommand(Guid Id, bool State) : ICommand<Result<bool>>;
}
