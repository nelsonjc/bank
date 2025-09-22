using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordService _passwordService;

        public CreateCustomerCommandHandler(IUnitOfWork unitOfWork, IPasswordService passwordService)
        {
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
        }
        public async Task<Result<Guid>> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
        {
            try
            {
                //Generación del pass
                var hashedPassword = _passwordService.GeneratePassFromEncryptPass(command.Password);

                // Crear la persona
                var person = new Person
                {
                    Name = command.Name,
                    Gender = command.Gender,
                    Age = command.Age,
                    IdentificationNumber = command.IdentificationNumber,
                    Address = command.Address,
                    PhoneNumber = command.PhoneNumber
                };

                // Crear el cliente asociado
                var customer = new Customer
                {
                    Password = hashedPassword,
                    State = command.State,
                    Person = person,
                };

                await _unitOfWork.CustomerRepository.AddAsync(customer);
                await _unitOfWork.SaveChangeAsync();

                return Result<Guid>.Ok(customer.Id);
            }
            catch (Exception ex)
            {
                // Aquí puedes loggear ex.Message si quieres
                return Result<Guid>.Fail(
                    $"Error creating customer: {(ex.InnerException != null ? ex.InnerException.Message : ex.Message)}"
                );
            }
        }
    }
}
