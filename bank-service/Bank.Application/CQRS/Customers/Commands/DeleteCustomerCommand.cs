using Bank.Application.Abstractions;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Customers.Commands
{
    public record DeleteCustomerCommand(Guid Id) : ICommand<Result<bool>>;
}
