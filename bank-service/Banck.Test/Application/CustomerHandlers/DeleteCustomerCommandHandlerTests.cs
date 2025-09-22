using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.CustomerHandlers
{
    [TestFixture]
    public class DeleteCustomerCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private DeleteCustomerCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                           .Returns(_customerRepositoryMock.Object);

            _handler = new DeleteCustomerCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldDeleteCustomer_WhenCustomerExists()
        {
            var customerId = Guid.NewGuid();

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(customerId, It.IsAny<string[]>()))
                .ReturnsAsync(new Customer { Id = customerId });

            _customerRepositoryMock
                .Setup(r => r.DeleteAsync(customerId))
                .Returns(Task.CompletedTask)
                .Verifiable();

            _unitOfWorkMock
                .Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var result = await _handler.Handle(new DeleteCustomerCommand(customerId), CancellationToken.None);

            result.Success.Should().BeTrue();

            _customerRepositoryMock.Verify(r => r.DeleteAsync(customerId), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenCustomerNotFound()
        {
            var customerId = Guid.NewGuid();

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(customerId, It.IsAny<string[]>()))
                .ReturnsAsync((Customer)null);

            var result = await _handler.Handle(new DeleteCustomerCommand(customerId), CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenExceptionThrown()
        {
            var customerId = Guid.NewGuid();

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(customerId, It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(new DeleteCustomerCommand(customerId), CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error deleting customer: Database error");
        }
    }
}
