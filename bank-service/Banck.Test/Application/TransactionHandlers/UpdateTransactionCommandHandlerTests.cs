using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.CQRS.Tansactions.Handlers;
using Bank.Application.Interfaces;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.TransactionHandlers
{
    [TestFixture]
    public class UpdateTransactionCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ITransactionValidator> _validatorMock;
        private Mock<IRepository<Transaction, Guid>> _transactionRepoMock;
        private UpdateTransactionCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _transactionRepoMock = new Mock<IRepository<Transaction, Guid>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.SetupGet(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);

            _validatorMock = new Mock<ITransactionValidator>();

            _handler = new UpdateTransactionCommandHandler(_unitOfWorkMock.Object, _validatorMock.Object);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionNotFound()
        {
            var command = new UpdateTransactionCommand(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Retiro, 100m);

            _transactionRepoMock.Setup(r => r.GetByIdAsync(command.IdTransaction))
                .ReturnsAsync((Transaction)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transaction not found");
        }

        [Test]
        public async Task Handle_ShouldFail_WhenValidatorFails()
        {
            var command = new UpdateTransactionCommand(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Retiro, 100m);
            var transaction = new Transaction { Id = command.IdTransaction, IdAccount = command.IdAccount };

            var transactions = new List<Transaction> { transaction };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(command.IdTransaction))
                .ReturnsAsync(transaction);

            _transactionRepoMock.Setup(r => r.FindAsync(x => x.IdAccount == command.IdAccount))
                .ReturnsAsync(transactions);

            _validatorMock.Setup(v => v.ValidateUpdateAsync(command, transactions, It.IsAny<CancellationToken>()))
                .Returns(Result<decimal>.Fail("Saldo insuficiente"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Saldo insuficiente");
        }

        [Test]
        public async Task Handle_ShouldReturnOk_WhenUpdateValid()
        {
            var command = new UpdateTransactionCommand(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Retiro, 200m);
            var transaction = new Transaction { Id = command.IdTransaction, IdAccount = command.IdAccount };

            var transactions = new List<Transaction> { transaction };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(command.IdTransaction))
                .ReturnsAsync(transaction);

            _transactionRepoMock.Setup(r => r.FindAsync(x => x.IdAccount == command.IdAccount))
                .ReturnsAsync(transactions);

            _validatorMock.Setup(v => v.ValidateUpdateAsync(command, transactions, It.IsAny<CancellationToken>()))
                .Returns(Result<decimal>.Ok(800m));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            _transactionRepoMock.Verify(r => r.Update(transaction), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
            transaction.Balance.Should().Be(800m);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            var command = new UpdateTransactionCommand(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Retiro, 200m);

            _transactionRepoMock.Setup(r => r.GetByIdAsync(command.IdTransaction))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Database error");
        }
    }
}
