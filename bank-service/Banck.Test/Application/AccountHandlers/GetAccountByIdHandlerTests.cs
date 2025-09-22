using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.AccountHandlers
{


    [TestFixture]
    public class GetAccountByIdHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetAccountByIdQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new GetAccountByIdHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnAccount_WhenAccountExists()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var account = new Account
            {
                Id = accountId,
                Number = "12345",
                AccountType = AccountType.Ahorro,
                OpeningBalance = 1000m,
                State = true
            };

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ReturnsAsync(account);

            var query = new GetAccountByIdQuery(accountId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.Id.Should().Be(accountId);
            result.Data.Number.Should().Be("12345");
            _unitOfWorkMock.Verify(u => u.AccountRepository.GetByIdAsync(accountId), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenAccountDoesNotExist()
        {
            // Arrange
            var accountId = Guid.NewGuid();

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId))
                .ReturnsAsync((Account)null);

            var query = new GetAccountByIdQuery(accountId);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("Account not found");
            result.Data.Should().BeNull();
            _unitOfWorkMock.Verify(u => u.AccountRepository.GetByIdAsync(accountId), Times.Once);
        }
    }
}
