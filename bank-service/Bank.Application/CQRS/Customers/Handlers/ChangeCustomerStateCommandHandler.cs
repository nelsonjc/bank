using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class ChangeCustomerStateCommandHandler : ICommandHandler<ChangeCustomerStateCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChangeCustomerStateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(ChangeCustomerStateCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(command.Id);
                if (customer == null) return Result<bool>.Fail("Customer not found");

                customer.State = command.State;
                _unitOfWork.CustomerRepository.Update(customer);
                await _unitOfWork.SaveChangeAsync();

                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Error changing customer state: {ex.Message}");
            }
        }
    }
}
