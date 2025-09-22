using Bank.Application.Abstractions;
using Bank.Domain.Common;
using Bank.Domain.Entities;

namespace Bank.Application.CQRS.Customers.Commands
{
    public record CreateCustomerCommand(
        string Password,
        bool State,
        string Name,
        Gender Gender,
        int Age,
        string IdentificationNumber,
        string Address,
        string PhoneNumber
    ) : ICommand<Result<Guid>>;

}
