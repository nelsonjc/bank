using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.Interfaces;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class CreateTransactionCommandHandler : ICommandHandler<CreateTransactionCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITransactionValidator _transactionValidator;

        public CreateTransactionCommandHandler(IUnitOfWork unitOfWork, ITransactionValidator transactionValidator)
        {
            _unitOfWork = unitOfWork;
            _transactionValidator = transactionValidator;
        }

        public async Task<Result<Guid>> Handle(CreateTransactionCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var transactions = await _unitOfWork.TransactionRepository.FindAsync(x => x.IdAccount == command.IdAccount);

                //Validación de retiros
                var balanceResult = _transactionValidator.ValidateAsync(command, transactions, cancellationToken);
                if (!balanceResult.Success)
                    return Result<Guid>.Fail(balanceResult.Error);

                decimal currentBalance = command.TransactionType == TransactionType.Retiro ? balanceResult.Data - command.Value : balanceResult.Data + command.Value;

                Transaction transaction = new()
                {
                    TransactionType = command.TransactionType,
                    Value = command.Value,
                    Balance = currentBalance,
                    IdAccount = command.IdAccount,
                    State = true
                };

                await _unitOfWork.TransactionRepository.AddAsync(transaction);
                await _unitOfWork.SaveChangeAsync();

                return Result<Guid>.Ok(transaction.Id);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Fail(ex.Message);
            }
        }
    }
}
