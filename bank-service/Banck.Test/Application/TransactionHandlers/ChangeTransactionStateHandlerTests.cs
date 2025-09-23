using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.CQRS.Tansactions.Handlers;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.TransactionHandlers
{
    [TestFixture]
    public class ChangeTransactionStateHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private ChangeTransactionStateCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new ChangeTransactionStateCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldChangeState_WhenTransactionExists()
        {
            var transactionId = Guid.NewGuid();
            var transaction = new Domain.Entities.Transaction { Id = transactionId, State = false };
            var command = new ChangeTransactionStateCommand(transactionId, true);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.GetByIdAsync(transactionId))
                .ReturnsAsync(transaction);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().BeTrue();
            transaction.State.Should().BeTrue();

            _unitOfWorkMock.Verify(u => u.TransactionRepository.Update(transaction), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionDoesNotExist()
        {
            var transactionId = Guid.NewGuid();
            var command = new ChangeTransactionStateCommand(transactionId, true);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.GetByIdAsync(transactionId))
                .ReturnsAsync((Domain.Entities.Transaction)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Transaction not found");

            _unitOfWorkMock.Verify(u => u.TransactionRepository.Update(It.IsAny<Domain.Entities.Transaction>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            var transactionId = Guid.NewGuid();
            var transaction = new Domain.Entities.Transaction { Id = transactionId, State = false };
            var command = new ChangeTransactionStateCommand(transactionId, true);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.GetByIdAsync(transactionId))
                .ReturnsAsync(transaction);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.Update(transaction))
                .Throws(new Exception("DB error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
        }

        [Test]
        public async Task Handle_ShouldFail_WhenSaveChangeThrowsException()
        {
            var transactionId = Guid.NewGuid();
            var transaction = new Domain.Entities.Transaction { Id = transactionId, State = false };
            var command = new ChangeTransactionStateCommand(transactionId, true);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.GetByIdAsync(transactionId))
                .ReturnsAsync(transaction);

            _unitOfWorkMock.Setup(u => u.SaveChangeAsync())
                .ThrowsAsync(new Exception("Save failed"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Save failed");
        }
    }
}
