using Bank.API.Controllers;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bank.Test.API
{
    [TestFixture]
    public class AccountControllerTests
    {
        private Mock<ICommandDispatcher> _commandDispatcherMock;
        private Mock<IQueryDispatcher> _queryDispatcherMock;
        private AccountController _controller;

        [SetUp]
        public void Setup()
        {
            _commandDispatcherMock = new Mock<ICommandDispatcher>();
            _queryDispatcherMock = new Mock<IQueryDispatcher>();
            _controller = new AccountController(_commandDispatcherMock.Object, _queryDispatcherMock.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose(); 
        }

        [Test]
        public async Task GetById_ShouldReturnOk_WhenAccountExists()
        {
            var id = Guid.NewGuid();
            var account = new AccountDto { IdAccount = id, Number = "123" };
            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetAccountByIdQuery, Result<AccountDto>>(It.IsAny<GetAccountByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AccountDto>.Ok(account));

            var result = await _controller.GetById(id, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeOfType<Result<AccountDto>>()
                .Which.Data.Should().BeEquivalentTo(account);
        }


        [Test]
        public async Task GetById_ShouldReturnNotFound_WhenAccountDoesNotExist()
        {
            var id = Guid.NewGuid();
            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetAccountByIdQuery, Result<AccountDto>>(It.IsAny<GetAccountByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<AccountDto>.Fail("Account not found"));

            var result = await _controller.GetById(id, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>()
                .Which.Value.Should().Be("Account not found");
        }

        [Test]
        public async Task GetAll_ShouldReturnOk_WithAccounts()
        {
            var accounts = new List<AccountDto> { new() { IdAccount = Guid.NewGuid(), Number = "111" } };
            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetAllAccountsQuery, Result<IEnumerable<AccountDto>>>(It.IsAny<GetAllAccountsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IEnumerable<AccountDto>>.Ok(accounts));

            var result = await _controller.GetAll(CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeOfType<Result<IEnumerable<AccountDto>>>()
                .Which.Data.Should().BeEquivalentTo(accounts);
        }


        [Test]
        public async Task Create_ShouldReturnOk_WhenSuccess()
        {
            var command = new CreateAccountCommand(Guid.NewGuid(), "123", AccountType.Ahorro, 500m, true);
            var accountId = Guid.NewGuid();
            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateAccountCommand, Result<Guid>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Ok(accountId));

            var result = await _controller.Create(command, CancellationToken.None);

            result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeOfType<Result<Guid>>()
                .Which.Data.Should().Be(accountId);
        }


        [Test]
        public async Task Create_ShouldReturnBadRequest_WhenFails()
        {
            var command = new CreateAccountCommand(Guid.NewGuid(), "123", AccountType.Ahorro, 500m, true);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateAccountCommand, Result<Guid>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Fail("Error"));

            var result = await _controller.Create(command, CancellationToken.None);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().Be("Error");
        }

        [Test]
        public async Task Update_ShouldReturnBadRequest_WhenIdMismatch()
        {
            var id = Guid.NewGuid();
            var command = new UpdateAccountCommand(Guid.NewGuid(), Guid.NewGuid(), "123", AccountType.Ahorro, 500m, true);

            var result = await _controller.Update(id, command, CancellationToken.None);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().Be("Id mismatch");
        }

        [Test]
        public async Task Update_ShouldReturnOk_WhenSuccess()
        {
            var id = Guid.NewGuid();
            var command = new UpdateAccountCommand(id,Guid.NewGuid(), "123", AccountType.Ahorro, 500m, true);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateAccountCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.Update(id, command, CancellationToken.None);

            result.Should().BeOfType<OkResult>();
        }

        [Test]
        public async Task Update_ShouldReturnNotFound_WhenFails()
        {
            var id = Guid.NewGuid();
            var command = new UpdateAccountCommand(id, Guid.NewGuid(), "123", AccountType.Ahorro, 500m, true);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateAccountCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Account not found"));

            var result = await _controller.Update(id, command, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>()
                .Which.Value.Should().Be("Account not found");
        }

        [Test]
        public async Task ChangeState_ShouldReturnOk_WhenSuccess()
        {
            var id = Guid.NewGuid();
            var command = new ChangeAccountStateCommand(id, true);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<ChangeAccountStateCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.ChangeState(id, true, CancellationToken.None);

            result.Should().BeOfType<OkResult>();
        }

        [Test]
        public async Task ChangeState_ShouldReturnNotFound_WhenFails()
        {
            var id = Guid.NewGuid();
            var command = new ChangeAccountStateCommand(id, true);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<ChangeAccountStateCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Account not found"));

            var result = await _controller.ChangeState(id, true, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>()
                .Which.Value.Should().Be("Account not found");
        }

        [Test]
        public async Task Delete_ShouldReturnOk_WhenSuccess()
        {
            var id = Guid.NewGuid();
            var command = new DeleteAccountCommand(id);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<DeleteAccountCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            var result = await _controller.Delete(id, CancellationToken.None);

            result.Should().BeOfType<OkResult>();
        }

        [Test]
        public async Task Delete_ShouldReturnNotFound_WhenFails()
        {
            var id = Guid.NewGuid();
            var command = new DeleteAccountCommand(id);
            _commandDispatcherMock
                .Setup(c => c.Dispatch<DeleteAccountCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Account not found"));

            var result = await _controller.Delete(id, CancellationToken.None);

            result.Should().BeOfType<NotFoundObjectResult>()
                .Which.Value.Should().Be("Account not found");
        }
    }
}
