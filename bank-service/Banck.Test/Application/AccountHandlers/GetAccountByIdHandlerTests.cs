using Bank.Application.CQRS.Accounts.Handlers;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Bank.Test.Handlers;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.AccountHandlers
{


    [TestFixture]
    public class GetAccountByIdHandlerTests : TestBase
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetAccountByIdQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new GetAccountByIdQueryHandler(_unitOfWorkMock.Object, Mapper);
        }

        [Test]
        public async Task Handle_ShouldReturnAccount_WhenAccountExists()
        {
            var accountId = Guid.NewGuid();
            var account = new Account
            {
                Id = accountId,
                Number = "12345",
                AccountType = AccountType.Ahorro,
                OpeningBalance = 1000m,
                State = true
            };

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId, It.IsAny<string[]>()))
                .ReturnsAsync(account);

            var query = new GetAccountByIdQuery(accountId);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data.IdAccount.Should().Be(accountId);
            result.Data.Number.Should().Be("12345");

            _unitOfWorkMock.Verify(u => u.AccountRepository.GetByIdAsync(accountId, It.IsAny<string[]>()), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenAccountDoesNotExist()
        {
            var accountId = Guid.NewGuid();

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetByIdAsync(accountId, It.IsAny<string[]>()))
                .ReturnsAsync((Account)null);

            var query = new GetAccountByIdQuery(accountId);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Account not found");
            result.Data.Should().BeNull();

            _unitOfWorkMock.Verify(u => u.AccountRepository.GetByIdAsync(accountId, It.IsAny<string[]>()), Times.Once);
        }
    }
}
