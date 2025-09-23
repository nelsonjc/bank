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
    public class CreateTransactionCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ITransactionValidator> _validatorMock;
        private CreateTransactionCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()))
                .Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask);

            _validatorMock = new Mock<ITransactionValidator>();

            _handler = new CreateTransactionCommandHandler(_unitOfWorkMock.Object, _validatorMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnOk_WhenTransactionValid()
        {
            var command = new CreateTransactionCommand(TransactionType.Deposito, 500m, Guid.NewGuid());
            var transactions = new List<Transaction>();

            _unitOfWorkMock.Setup(u => u.TransactionRepository.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Transaction, bool>>>()))
                .ReturnsAsync(transactions);

            _validatorMock.Setup(v => v.ValidateAsync(command, transactions, It.IsAny<CancellationToken>()))
                .Returns(Result<decimal>.Ok(0m));

            // Mock para asignar un Id cuando se agrega la transacción
            _unitOfWorkMock.Setup(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()))
                .Callback<Transaction>(t => t.Id = Guid.NewGuid())
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeEmpty(); // ahora debería pasar
            _unitOfWorkMock.Verify(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }


        [Test]
        public async Task Handle_ShouldReturnFail_WhenValidatorFails()
        {
            var command = new CreateTransactionCommand(TransactionType.Retiro, 1000m, Guid.NewGuid());
            var transactions = new List<Transaction>();

            _unitOfWorkMock.Setup(u => u.TransactionRepository.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Transaction, bool>>>()))
                .ReturnsAsync(transactions);

            _validatorMock.Setup(v => v.ValidateAsync(command, transactions, It.IsAny<CancellationToken>()))
                .Returns(Result<decimal>.Fail("Saldo no disponible"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Saldo no disponible");
            _unitOfWorkMock.Verify(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenRepositoryThrowsException()
        {
            var command = new CreateTransactionCommand(TransactionType.Deposito, 500m, Guid.NewGuid());

            _unitOfWorkMock.Setup(u => u.TransactionRepository.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Transaction, bool>>>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
        }
    }
}
