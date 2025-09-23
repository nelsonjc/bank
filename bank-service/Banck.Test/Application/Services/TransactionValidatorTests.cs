using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.Services;
using Bank.Domain.Entities;
using Bank.Domain.Options;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace Bank.Test.Application.Services
{
    [TestFixture]
    public class TransactionValidatorTests
    {
        private TransactionValidator _validator;
        private TransactionsOptions _options;

        [SetUp]
        public void Setup()
        {
            _options = new TransactionsOptions
            {
                MaximumValue = 1000m
            };
            _validator = new TransactionValidator(Options.Create(_options));
        }

        [Test]
        public void ValidateAsync_ShouldReturnOk_WhenNoTransactions()
        {
            var command = new CreateTransactionCommand(TransactionType.Deposito, 500m, Guid.NewGuid());
            var transactions = new List<Transaction>();

            var result = _validator.ValidateAsync(command, transactions, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().Be(0m);
        }

        [Test]
        public void ValidateAsync_ShouldFail_WhenWithdrawalExceedsBalance()
        {
            var command = new CreateTransactionCommand(TransactionType.Retiro, 200m, Guid.NewGuid());
            var transactions = new List<Transaction>
            {
                new Transaction { TransactionType = TransactionType.Deposito, Value = 100m }
            };

            var result = _validator.ValidateAsync(command, transactions, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Saldo no disponible");
        }

        [Test]
        public void ValidateAsync_ShouldReturnOk_WhenWithdrawalWithinLimit()
        {
            var command = new CreateTransactionCommand(TransactionType.Retiro, 200m, Guid.NewGuid());
            var transactions = new List<Transaction>
            {
                new Transaction { TransactionType = TransactionType.Deposito, Value = 1000m },
                new Transaction { TransactionType = TransactionType.Retiro, Value = 300m, CreatedAt = DateTime.UtcNow.AddDays(-1) }
            };

            var result = _validator.ValidateAsync(command, transactions, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().Be(700m); // 1000 - 300
        }

        [Test]
        public void ValidateUpdateAsync_ShouldFail_WhenTransactionNotFound()
        {
            var command = new UpdateTransactionCommand(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Retiro, 100m);
            var transactions = new List<Transaction>();

            var result = _validator.ValidateUpdateAsync(command, transactions, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transacción no encontrada");
        }
    }
}
