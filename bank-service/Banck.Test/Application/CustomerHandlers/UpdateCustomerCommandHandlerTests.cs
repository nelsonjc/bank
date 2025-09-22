using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.CustomerHandlers
{
    [TestFixture]
    public class UpdateCustomerCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private UpdateCustomerCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                           .Returns(_customerRepositoryMock.Object);

            _handler = new UpdateCustomerCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ShouldUpdateCustomer_WhenCustomerExists()
        {
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Password = "oldpass",
                State = false,
                Person = new Person { Name = "Old Name", Gender = Gender.Masculino, Age = 25 }
            };

            var command = new UpdateCustomerCommand(
                customer.Id,
                Password: "newpass",
                State: true,
                Name: "New Name",
                Gender: Gender.Femenino,
                Age: 30,
                IdentificationNumber: "98765",
                Address: "New Street",
                PhoneNumber: "555-9999"
            );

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
            customer.Password.Should().Be(command.Password);
            customer.State.Should().Be(command.State);
            customer.Person.Name.Should().Be(command.Name);
            customer.Person.Gender.Should().Be(command.Gender);
            customer.Person.Age.Should().Be(command.Age);
            customer.Person.IdentificationNumber.Should().Be(command.IdentificationNumber);
            customer.Person.Address.Should().Be(command.Address);
            customer.Person.PhoneNumber.Should().Be(command.PhoneNumber);

            _customerRepositoryMock.Verify(r => r.Update(customer), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenCustomerNotFound()
        {
            var id = Guid.NewGuid();
            var command = new UpdateCustomerCommand(id, "pass", true, "Name", Gender.Masculino, 20, "123", "Addr", "555");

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
            var command = new UpdateCustomerCommand(id, "pass", true, "Name", Gender.Masculino, 20, "123", "Addr", "555");

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error updating customer: Database error");
        }
    }
}
