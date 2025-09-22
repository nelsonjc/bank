using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCustomerCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(DeleteCustomerCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(command.Id);
                if (customer == null) return Result<bool>.Fail("Customer not found");

                await _unitOfWork.CustomerRepository.DeleteAsync(command.Id);
                await _unitOfWork.SaveChangeAsync();

                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Error deleting customer: {ex.Message}");
            }
        }
    }
}
