using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;


namespace Bank.Test.Application.AccountHandlers
{
    [TestFixture]
    public class CreateAccountHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private CreateAccountCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new CreateAccountCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldCreateAccount_WhenCommandIsValid()
        {
            var command = new CreateAccountCommand(Guid.NewGuid(), "12345", AccountType.Ahorro, 1000m, true);
            var generatedId = Guid.NewGuid();

            // Mock CustomerRepository para que devuelva un cliente existente
            _unitOfWorkMock.Setup(u => u.CustomerRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Domain.Entities.Customer { Id = command.IdCustomer });

            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.RollbackAsync()).Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.AccountRepository.AddAsync(It.IsAny<Account>()))
                .Callback<Account>(a => a.Id = generatedId)
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().Be(generatedId);

            _unitOfWorkMock.Verify(u => u.AccountRepository.AddAsync(It.IsAny<Account>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
        }



        [Test]
        public async Task Handle_ShouldFail_WhenAccountNumberIsEmpty()
        {
            var command = new CreateAccountCommand(Guid.NewGuid(), "", AccountType.Corriente, 500m, true);

            _unitOfWorkMock.Setup(u => u.CustomerRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Domain.Entities.Customer { Id = command.IdCustomer });

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account number is required.");

            _unitOfWorkMock.Verify(u => u.AccountRepository.AddAsync(It.IsAny<Account>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.TransactionRepository.AddAsync(It.IsAny<Transaction>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            var command = new CreateAccountCommand(Guid.NewGuid(), "88888", AccountType.Ahorro, 200m, true);

            _unitOfWorkMock.Setup(u => u.CustomerRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Domain.Entities.Customer { Id = command.IdCustomer });

            _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.RollbackAsync()).Returns(Task.CompletedTask);

            _unitOfWorkMock.Setup(u => u.AccountRepository.AddAsync(It.IsAny<Account>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");

            _unitOfWorkMock.Verify(u => u.AccountRepository.AddAsync(It.IsAny<Account>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.RollbackAsync(), Times.Once);
        }

    }
}
