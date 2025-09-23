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
    public class GetAllAccountsHandlerTests : TestBase
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private GetAllAccountsQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _handler = new GetAllAccountsQueryHandler(_unitOfWorkMock.Object, Mapper);
        }

        [Test]
        public async Task Handle_ShouldReturnAccounts_WhenAccountsExist()
        {
            var accounts = new List<Account>
            {
                new Account { Id = Guid.NewGuid(), Number = "12345", AccountType = AccountType.Ahorro, OpeningBalance = 500m, State = true },
                new Account { Id = Guid.NewGuid(), Number = "67890", AccountType = AccountType.Corriente, OpeningBalance = 1000m, State = false }
            };

            _unitOfWorkMock.Setup(u => u.AccountRepository.GetAllAsync(It.IsAny<string[]>()))
                .ReturnsAsync(accounts);

            var query = new GetAllAccountsQuery();

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().HaveCount(2);
            result.Data.Should().Contain(a => a.Number == "12345");
            result.Data.Should().Contain(a => a.Number == "67890");

            _unitOfWorkMock.Verify(u => u.AccountRepository.GetAllAsync(It.IsAny<string[]>()), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnEmptyList_WhenNoAccountsExist()
        {
            _unitOfWorkMock.Setup(u => u.AccountRepository.GetAllAsync(It.IsAny<string[]>()))
                .ReturnsAsync(new List<Account>());

            var query = new GetAllAccountsQuery();

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().BeEmpty();

            _unitOfWorkMock.Verify(u => u.AccountRepository.GetAllAsync(It.IsAny<string[]>()), Times.Once);
        }
    }
}
