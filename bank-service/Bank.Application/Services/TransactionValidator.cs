using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.Interfaces;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Options;
using Microsoft.Extensions.Options;

namespace Bank.Application.Services
{
    public class TransactionValidator : ITransactionValidator
    {
        private readonly TransactionsOptions _options;

        public TransactionValidator(IOptions<TransactionsOptions> options)
        {
            _options = options.Value;
        }


        public Result<decimal> ValidateAsync(CreateTransactionCommand command, IEnumerable<Transaction> transactions, CancellationToken cancellationToken) => ValidateInternal(command.TransactionType, command.Value, transactions);

        public Result<decimal> ValidateUpdateAsync(UpdateTransactionCommand command, IEnumerable<Transaction> transactions, CancellationToken cancellationToken)
        {
            var transactionToUpdate = transactions.FirstOrDefault(x => x.Id == command.IdTransaction);
            if (transactionToUpdate == null)
                return Result<decimal>.Fail("Transacción no encontrada");

            var updatedTransactions = transactions
                .Where(x => x.Id != command.IdTransaction)
                .ToList();

            updatedTransactions.Add(new Transaction
            {
                Id = command.IdTransaction,
                IdAccount = command.IdAccount,
                TransactionType = command.TransactionType,
                Value = command.Value,
                CreatedAt = transactionToUpdate.CreatedAt
            });

            return ValidateInternal(command.TransactionType, command.Value, updatedTransactions);
        }

        private Result<decimal> ValidateInternal(TransactionType type, decimal value, IEnumerable<Transaction> transactions)
        {
            decimal balance = 0;
            if (transactions.Any())
            {
                switch (type)
                {
                    case TransactionType.Retiro:

                        decimal withdrawalAmount = transactions.Where(x => x.TransactionType == TransactionType.Retiro).Sum(x => x.Value);
                        decimal depositAmount = transactions.Where(x => x.TransactionType == TransactionType.Deposito).Sum(x => x.Value);
                        balance = depositAmount - withdrawalAmount;

                        if (depositAmount < withdrawalAmount || value > balance)
                            return Result<decimal>.Fail("Saldo no disponible");

                        if (transactions.Any(x => x.TransactionType == TransactionType.Retiro && x.CreatedAt.Date == DateTime.UtcNow.Date))
                        {
                            decimal withdrawalAmountToday = transactions
                                .Where(x => x.TransactionType == TransactionType.Retiro && x.CreatedAt.Date == DateTime.UtcNow.Date)
                                .Sum(x => x.Value);

                            if (withdrawalAmountToday > _options.MaximumValue)
                                return Result<decimal>.Fail("Cupo diario excedido");
                        }

                        if (value >= _options.MaximumValue)
                            return Result<decimal>.Fail("Cupo diario excedido");

                        break;

                    case TransactionType.Deposito:
                        decimal withdrawal = transactions.Where(x => x.TransactionType == TransactionType.Retiro).Sum(x => x.Value);
                        decimal deposit = transactions.Where(x => x.TransactionType == TransactionType.Deposito).Sum(x => x.Value);
                        balance = deposit - withdrawal;
                        break;
                }
            }

            return Result<decimal>.Ok(balance);
        }
    }
}
