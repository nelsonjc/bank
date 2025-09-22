using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.AccountHandlers
{

    [TestFixture]
    public class UpdateAccountHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private UpdateAccountCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new UpdateAccountCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldUpdateAccount_WhenAccountExists()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var account = new Account
            {
                Id = accountId,
                Number = "12345",
                AccountType = AccountType.Ahorro,
                OpeningBalance = 500m
            };

            var command = new UpdateAccountCommand(accountId, "67890", AccountType.Corriente, 1000m);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ReturnsAsync(account);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().BeTrue();
            account.Number.Should().Be("67890");
            account.AccountType.Should().Be(AccountType.Corriente);
            account.OpeningBalance.Should().Be(1000m);

            _unitOfWorkMock.Verify(u => u.AccountRepository.Update(It.IsAny<Account>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenAccountDoesNotExist()
        {
            // Arrange
            var command = new UpdateAccountCommand(Guid.NewGuid(), "11111", AccountType.Ahorro, 200m);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(command.Id))
                .ReturnsAsync((Account)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account not found");

            _unitOfWorkMock.Verify(u => u.AccountRepository.Update(It.IsAny<Account>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var account = new Account { Id = accountId };

            var command = new UpdateAccountCommand(accountId, "22222", AccountType.Corriente, 300m);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ReturnsAsync(account);

            _unitOfWorkMock.Setup(u => u.AccountRepository.Update(It.IsAny<Account>()))
                .Throws(new Exception("DB error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
        }
    }
}
