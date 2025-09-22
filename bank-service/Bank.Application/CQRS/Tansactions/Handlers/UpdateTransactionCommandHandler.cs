using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.Interfaces;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using System.Transactions;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class UpdateTransactionCommandHandler : ICommandHandler<UpdateTransactionCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITransactionValidator _transactionValidator;

        public UpdateTransactionCommandHandler(IUnitOfWork unitOfWork, ITransactionValidator transactionValidator)
        {
            _unitOfWork = unitOfWork;
            _transactionValidator = transactionValidator;
        }

        public async Task<Result<bool>> Handle(UpdateTransactionCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(command.IdTransaction);
                if (transaction == null || transaction.IsDeleted)
                    return Result<bool>.Fail("Transaction not found");


                var transactions = await _unitOfWork.TransactionRepository.FindAsync(x => x.IdAccount == command.IdAccount);

                //Validación de retiros
                var balanceResult = _transactionValidator.ValidateUpdateAsync(command, transactions, cancellationToken);
                if (!balanceResult.Success)
                    return Result<bool>.Fail(balanceResult.Error);


                transaction.TransactionType = command.TransactionType;
                transaction.Value = command.Value;
                transaction.Balance = balanceResult.Data;
                transaction.IdAccount = command.IdAccount;
                transaction.State = true;

                _unitOfWork.TransactionRepository.Update(transaction);
                await _unitOfWork.SaveChangeAsync();
                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex.Message);
            }
        }
    }
}
