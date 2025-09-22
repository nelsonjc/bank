using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.CustomerHandlers
{
    [TestFixture]
    public class ChangeCustomerStateCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private ChangeCustomerStateCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                           .Returns(_customerRepositoryMock.Object);

            _handler = new ChangeCustomerStateCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldChangeState_WhenCustomerExists()
        {
            var customer = new Customer { Id = Guid.NewGuid(), State = false };
            var command = new ChangeCustomerStateCommand(customer.Id, true);

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<string[]>()))
                .ReturnsAsync(customer);

            _customerRepositoryMock
                .Setup(r => r.Update(customer))
                .Verifiable();

            _unitOfWorkMock
                .Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            customer.State.Should().BeTrue();
            _customerRepositoryMock.Verify(r => r.Update(customer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenCustomerNotFound()
        {
            var id = Guid.NewGuid();
            var command = new ChangeCustomerStateCommand(id, true);

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<string[]>()))
                .ReturnsAsync((Customer)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenExceptionThrown()
        {
            var id = Guid.NewGuid();
            var command = new ChangeCustomerStateCommand(id, true);

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error changing customer state: Database error");
        }
    }
}
