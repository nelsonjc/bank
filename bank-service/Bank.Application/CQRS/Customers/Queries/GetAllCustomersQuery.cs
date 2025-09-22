using Bank.Application.Abstractions;
using Bank.Application.DTOs;
using Bank.Domain.Common;

namespace Bank.Application.CQRS.Customers.Queries
{
    public record GetAllCustomersQuery() : IQuery<Result<IEnumerable<CustomerDto>>>;
}
