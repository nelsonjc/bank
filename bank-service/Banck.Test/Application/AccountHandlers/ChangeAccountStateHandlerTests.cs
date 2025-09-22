using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.AccountHandlers
{
    [TestFixture]
    public class ChangeAccountStateHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private ChangeAccountStateCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new ChangeAccountStateCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldChangeState_WhenAccountExists()
        {
            // Arrange
            var account = new Account { Id = Guid.NewGuid(), Number = "12345", State = true };
            var command = new ChangeAccountStateCommand(account.Id, false);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(account.Id))
                .ReturnsAsync(account);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().BeTrue();
            account.State.Should().BeFalse();
            _unitOfWorkMock.Verify(u => u.AccountRepository.Update(account), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenAccountDoesNotExist()
        {
            // Arrange
            var command = new ChangeAccountStateCommand(Guid.NewGuid(), false);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Account?)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Account not found");
            _unitOfWorkMock.Verify(u => u.AccountRepository.Update(It.IsAny<Account>()), Times.Never);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            // Arrange
            var command = new ChangeAccountStateCommand(Guid.NewGuid(), false);

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("DB error");
        }
    }
}
