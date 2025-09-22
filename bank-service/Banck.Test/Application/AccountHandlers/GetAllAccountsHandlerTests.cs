using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.AccountHandlers
{
    [TestFixture]
    public class GetAllAccountsHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetAllAccountsQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new GetAllAccountsHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnAccounts_WhenAccountsExist()
        {
            // Arrange
            var accounts = new List<Account>
            {
                new Account { Id = Guid.NewGuid(), Number = "12345", AccountType = AccountType.Ahorro, OpeningBalance = 500m, State = true },
                new Account { Id = Guid.NewGuid(), Number = "67890", AccountType = AccountType.Corriente, OpeningBalance = 1000m, State = false }
            };

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetAllAsync())
                .ReturnsAsync(accounts);

            var query = new GetAllAccountsQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().HaveCount(2);
            result.Data.Should().Contain(a => a.Number == "12345");
            _unitOfWorkMock.Verify(u => u.AccountRepository.GetAllAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnEmptyList_WhenNoAccountsExist()
        {
            // Arrange
            _unitOfWorkMock.Setup(u => u.AccountRepository.GetAllAsync())
                .ReturnsAsync(new List<Account>());

            var query = new GetAllAccountsQuery();

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().BeEmpty();
            _unitOfWorkMock.Verify(u => u.AccountRepository.GetAllAsync(), Times.Once);
        }
    }
}
