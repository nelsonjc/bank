using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Moq;
using FluentAssertions;

namespace Bank.Test.Application.AccountHandlers
{
    [TestFixture]
    public class DeleteAccountHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private DeleteAccountCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new DeleteAccountCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldDeleteAccount_WhenAccountExists()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var account = new Account { Id = accountId, Number = "12345" };
            var command = new DeleteAccountCommand(accountId);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ReturnsAsync(account);

            _unitOfWorkMock.Setup(u => u.AccountRepository.DeleteAsync(accountId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().BeTrue();
            _unitOfWorkMock.Verify(u => u.AccountRepository.DeleteAsync(accountId), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenAccountDoesNotExist()
        {
            // Arrange
            var command = new DeleteAccountCommand(Guid.NewGuid());

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Account?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account not found");
            _unitOfWorkMock.Verify(u => u.AccountRepository.DeleteAsync(It.IsAny<Guid>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var command = new DeleteAccountCommand(accountId);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
            _unitOfWorkMock.Verify(u => u.AccountRepository.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        }
    }
}
