using AutoMapper;
using Bank.Application.CQRS.Tansactions.Handlers;
using Bank.Application.CQRS.Tansactions.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.TransactionHandlers
{
    [TestFixture]
    public class GetAllTransactionsQueryHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Transaction, Guid>> _transactionRepoMock;
        private Mock<IMapper> _mapperMock;
        private GetAllTransactionsQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _transactionRepoMock = new Mock<IRepository<Transaction, Guid>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.SetupGet(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);

            _mapperMock = new Mock<IMapper>();

            _handler = new GetAllTransactionsQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnMappedTransactions_WhenRepositoryReturnsData()
        {
            var transactions = new List<Transaction>
            {
                new() { Id = Guid.NewGuid(), Value = 100m },
                new() { Id = Guid.NewGuid(), Value = 200m }
            };

            _transactionRepoMock.Setup(r => r.GetAllAsync(It.IsAny<string[]>()))
                .ReturnsAsync(transactions);

            var mappedDtos = new List<TransactionDto>
            {
                new TransactionDto { IdTransaction = transactions[0].Id, Value = 100m },
                new TransactionDto { IdTransaction = transactions[1].Id, Value = 200m }
            };

            _mapperMock.Setup(m => m.Map<List<TransactionDto>>(transactions))
                .Returns(mappedDtos);

            var query = new GetAllTransactionsQuery();
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(mappedDtos);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            _transactionRepoMock.Setup(r => r.GetAllAsync(It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var query = new GetAllTransactionsQuery();
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Database error");
        }
    }
}
