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
    public class GetTransactionByIdQueryHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Transaction, Guid>> _transactionRepoMock;
        private Mock<IMapper> _mapperMock;
        private GetTransactionByIdQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _transactionRepoMock = new Mock<IRepository<Transaction, Guid>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.SetupGet(u => u.TransactionRepository).Returns(_transactionRepoMock.Object);

            _mapperMock = new Mock<IMapper>();

            _handler = new GetTransactionByIdQueryHandler(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        [Test]
        public async Task Handle_ShouldReturnMappedTransaction_WhenTransactionExists()
        {
            var transactionId = Guid.NewGuid();
            var transaction = new Transaction
            {
                Id = transactionId,
                Value = 100m,
                IsDeleted = false
            };

            var transactionDto = new TransactionDto
            {
                IdTransaction = transactionId,
                Value = 100m
            };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId, It.IsAny<string[]>()))
                .ReturnsAsync(transaction);

            _mapperMock.Setup(m => m.Map<TransactionDto>(transaction))
                .Returns(transactionDto);

            var query = new GetTransactionByIdQuery(transactionId);
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().BeEquivalentTo(transactionDto);
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionNotFound()
        {
            var transactionId = Guid.NewGuid();

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId, It.IsAny<string[]>()))
                .ReturnsAsync((Transaction)null);

            var query = new GetTransactionByIdQuery(transactionId);
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transaction not found");
        }

        [Test]
        public async Task Handle_ShouldFail_WhenTransactionIsDeleted()
        {
            var transactionId = Guid.NewGuid();
            var transaction = new Transaction
            {
                Id = transactionId,
                IsDeleted = true
            };

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId, It.IsAny<string[]>()))
                .ReturnsAsync(transaction);

            var query = new GetTransactionByIdQuery(transactionId);
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Transaction not found");
        }

        [Test]
        public async Task Handle_ShouldFail_WhenRepositoryThrowsException()
        {
            var transactionId = Guid.NewGuid();

            _transactionRepoMock.Setup(r => r.GetByIdAsync(transactionId, It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var query = new GetTransactionByIdQuery(transactionId);
            var result = await _handler.Handle(query, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Database error");
        }
    }
}
