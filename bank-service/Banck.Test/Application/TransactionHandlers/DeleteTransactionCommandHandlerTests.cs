using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.CQRS.Tansactions.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.TransactionHandlers
{
    [TestFixture]
    public class DeleteTransactionCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Transaction, Guid>> _transactionRepoMock;
        private DeleteTransactionCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _transactionRepoMock = new Mock<IRepository<Transaction, Guid>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.SetupGet(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);

            _handler = new DeleteTransactionCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnOk_WhenTransactionExists()
        {
            var transactionId = Guid.NewGuid();
            var command = new DeleteTransactionCommand(transactionId);

            var transaction = new Transaction
            {
                Id = transactionId,
                IsDeleted = false
            };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId))
                .ReturnsAsync(transaction);

            _transactionRepoMock.Setup(r => r.DeleteAsync(transactionId))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().BeTrue();
            _transactionRepoMock.Verify(r => r.DeleteAsync(transactionId), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionNotFound()
        {
            var transactionId = Guid.NewGuid();
            var command = new DeleteTransactionCommand(transactionId);

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId))
                .ReturnsAsync((Transaction)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transaction not found");
            _transactionRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionAlreadyDeleted()
        {
            var transactionId = Guid.NewGuid();
            var command = new DeleteTransactionCommand(transactionId);

            var transaction = new Transaction
            {
                Id = transactionId,
                IsDeleted = true
            };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId))
                .ReturnsAsync(transaction);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transaction not found");
            _transactionRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenExceptionOccurs()
        {
            var transactionId = Guid.NewGuid();
            var command = new DeleteTransactionCommand(transactionId);

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Database error");
            _transactionRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }
    }
}
