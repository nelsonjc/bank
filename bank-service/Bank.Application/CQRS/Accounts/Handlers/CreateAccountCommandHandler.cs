using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class CreateAccountCommandHandler : ICommandHandler<CreateAccountCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAccountCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateAccountCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(command.IdCustomer);
                if (customer is null)
                    return Result<Guid>.Fail("Customer not exists.");

                // Validación sencilla
                if (string.IsNullOrWhiteSpace(command.Number))
                    return Result<Guid>.Fail("Account number is required.");

                if (command.OpeningBalance < 0)
                    return Result<Guid>.Fail("Opening balance cannot be negative.");

                await _unitOfWork.BeginTransactionAsync();

                // Registro la cuenta
                var account = new Account
                {
                    Number = command.Number,
                    AccountType = command.AccountType,
                    OpeningBalance = command.OpeningBalance,
                    IdCustomer = command.IdCustomer,
                    State = command.State
                };

                await _unitOfWork.AccountRepository.AddAsync(account);

                // Registro la transacción
                var transaction = new Transaction()
                {
                    TransactionType = TransactionType.Deposito,
                    Value = command.OpeningBalance,
                    Balance = command.OpeningBalance,
                    State = true,
                    IdAccount = account.Id,
                };

                await _unitOfWork.TransactionRepository.AddAsync(transaction);

                await _unitOfWork.SaveChangeAsync();
                await _unitOfWork.CommitAsync();


                return Result<Guid>.Ok(account.Id);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                return Result<Guid>.Fail(ex.Message);
            }
        }
    }
}
