using Bank.API.Controllers;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Application.CQRS.Tansactions.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bank.Test.API
{
    [TestFixture]
    public class TransactionControllerTests
    {
        private Mock<ICommandDispatcher> _commandDispatcherMock;
        private Mock<IQueryDispatcher> _queryDispatcherMock;
        private TransactionController _controller;

        [SetUp]
        public void Setup()
        {
            _commandDispatcherMock = new Mock<ICommandDispatcher>();
            _queryDispatcherMock = new Mock<IQueryDispatcher>();
            _controller = new TransactionController(_commandDispatcherMock.Object, _queryDispatcherMock.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        [Test]
        public async Task GetById_ShouldReturnOk_WhenTransactionExists()
        {
            var transactionId = Guid.NewGuid();
            var dto = new TransactionDto { IdTransaction = transactionId };

            _queryDispatcherMock.Setup(q => q.Dispatch<GetTransactionByIdQuery, Result<TransactionDto>>(It.IsAny<GetTransactionByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TransactionDto>.Ok(dto));

            var result = await _controller.GetById(transactionId, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
            ((OkObjectResult)result).Value.Should().BeEquivalentTo(Result<TransactionDto>.Ok(dto));
        }

        [Test]
        public async Task GetById_ShouldReturnNotFound_WhenTransactionDoesNotExist()
        {
            var transactionId = Guid.NewGuid();

            _queryDispatcherMock.Setup(q => q.Dispatch<GetTransactionByIdQuery, Result<TransactionDto>>(It.IsAny<GetTransactionByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TransactionDto>.Fail("Not found"));

            var result = await _controller.GetById(transactionId, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Test]
        public async Task GetAll_ShouldReturnOkWithTransactions()
        {
            var transactions = new List<TransactionDto>
            {
                new TransactionDto { IdTransaction = Guid.NewGuid() },
                new TransactionDto { IdTransaction = Guid.NewGuid() }
            };

            _queryDispatcherMock.Setup(q => q.Dispatch<GetAllTransactionsQuery, Result<IEnumerable<TransactionDto>>>(It.IsAny<GetAllTransactionsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IEnumerable<TransactionDto>>.Ok(transactions));

            var result = await _controller.GetAll(CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
            ((OkObjectResult)result).Value.Should().BeEquivalentTo(Result<IEnumerable<TransactionDto>>.Ok(transactions));
        }

        [Test]
        public async Task Create_ShouldReturnOk_WhenCommandSucceeds()
        {
            var command = new CreateTransactionCommand(
                TransactionType.Deposito,
                100m,
                Guid.NewGuid()
            );
            var id = Guid.NewGuid();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateTransactionCommand, Result<Guid>>(It.IsAny<CreateTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Ok(id));

            var result = await _controller.Create(command, CancellationToken.None) as OkObjectResult;

            result.Should().NotBeNull();
            var resultValue = result.Value as Result<Guid>;
            resultValue.Should().NotBeNull();
            resultValue!.Success.Should().BeTrue();
            resultValue.Data.Should().Be(id);
        }

        [Test]
        public async Task Create_ShouldReturnBadRequest_WhenCommandFails()
        {
            var command = new CreateTransactionCommand(
                TransactionType.Deposito,
                100m,
                Guid.NewGuid()
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateTransactionCommand, Result<Guid>>(It.IsAny<CreateTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Fail("Error"));

            var result = await _controller.Create(command, CancellationToken.None);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeOfType<Result<Guid>>()
                .Which.Success.Should().BeFalse();
        }


        [Test]
        public async Task Update_ShouldReturnOk_WhenCommandSucceeds()
        {
            var accountId = Guid.NewGuid();
            var transactionId = Guid.NewGuid();
            var command = new UpdateTransactionCommand(
                accountId,
                transactionId,
                TransactionType.Retiro,
                200m
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateTransactionCommand, Result<bool>>(It.IsAny<UpdateTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.Update(transactionId, command, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task Update_ShouldReturnBadRequest_WhenIdMismatch()
        {
            var accountId = Guid.NewGuid();
            var transactionId = Guid.NewGuid();
            var command = new UpdateTransactionCommand(
                accountId,
                Guid.NewGuid(),
                TransactionType.Retiro,
                200m
            );

            var result = await _controller.Update(transactionId, command, CancellationToken.None);

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task Update_ShouldReturnNotFound_WhenCommandFails()
        {
            var accountId = Guid.NewGuid();
            var transactionId = Guid.NewGuid();
            var command = new UpdateTransactionCommand(
                accountId,
                transactionId,
                TransactionType.Retiro,
                200m
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateTransactionCommand, Result<bool>>(It.IsAny<UpdateTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Not found"));

            var result = await _controller.Update(transactionId, command, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>();
        }


        [Test]
        public async Task ChangeState_ShouldReturnOk_WhenCommandSucceeds()
        {
            var id = Guid.NewGuid();
            var state = true;

            _commandDispatcherMock.Setup(c => c.Dispatch<ChangeTransactionStateCommand, Result<bool>>(It.IsAny<ChangeTransactionStateCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.ChangeState(id, state, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task ChangeState_ShouldReturnNotFound_WhenCommandFails()
        {
            var id = Guid.NewGuid();
            var state = true;

            _commandDispatcherMock.Setup(c => c.Dispatch<ChangeTransactionStateCommand, Result<bool>>(It.IsAny<ChangeTransactionStateCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Not found"));

            var result = await _controller.ChangeState(id, state, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Test]
        public async Task Delete_ShouldReturnOk_WhenCommandSucceeds()
        {
            var id = Guid.NewGuid();

            _commandDispatcherMock.Setup(c => c.Dispatch<DeleteTransactionCommand, Result<bool>>(It.IsAny<DeleteTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.Delete(id, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task Delete_ShouldReturnNotFound_WhenCommandFails()
        {
            var id = Guid.NewGuid();

            _commandDispatcherMock.Setup(c => c.Dispatch<DeleteTransactionCommand, Result<bool>>(It.IsAny<DeleteTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Not found"));

            var result = await _controller.Delete(id, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}
