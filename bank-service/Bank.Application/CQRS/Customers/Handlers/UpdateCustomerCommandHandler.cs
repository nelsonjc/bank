using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCustomerCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(UpdateCustomerCommand command, CancellationToken cancellationToken)
        {
            try
            {
                // Traer customer con la persona incluida
                var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(command.IdCustomer, "Person");
                if (customer == null) return Result<bool>.Fail("Customer not found");

                // Actualizar datos de Customer
                customer.State = command.State;

                // Actualizar datos de Person a través de la navegación
                customer.Person.Name = command.Name;
                customer.Person.Gender = command.Gender;
                customer.Person.Age = command.Age;
                customer.Person.IdentificationNumber = command.IdentificationNumber;
                customer.Person.Address = command.Address;
                customer.Person.PhoneNumber = command.PhoneNumber;

                _unitOfWork.CustomerRepository.Update(customer);
                await _unitOfWork.SaveChangeAsync();

                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Error updating customer: {ex.Message}");
            }
        }
    }
}
