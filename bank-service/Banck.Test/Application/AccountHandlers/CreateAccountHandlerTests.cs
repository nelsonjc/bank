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
            // Arrange
            var command = new CreateAccountCommand("12345", AccountType.Ahorro, 1000m);

            _unitOfWorkMock.Setup(u => u.AccountRepository.AddAsync(It.IsAny<Account>()))
                .Callback<Account>(a => a.Id = Guid.NewGuid())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBe(Guid.Empty);
            _unitOfWorkMock.Verify(u => u.AccountRepository.AddAsync(It.IsAny<Account>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenAccountNumberIsEmpty()
        {
            // Arrange
            var command = new CreateAccountCommand("", AccountType.Corriente, 500m);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account number is required.");
            _unitOfWorkMock.Verify(u => u.AccountRepository.AddAsync(It.IsAny<Account>()), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            // Arrange
            var command = new CreateAccountCommand("88888", AccountType.Ahorro, 200m);

            _unitOfWorkMock.Setup(u => u.AccountRepository.AddAsync(It.IsAny<Account>()))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
        }
    }
}
