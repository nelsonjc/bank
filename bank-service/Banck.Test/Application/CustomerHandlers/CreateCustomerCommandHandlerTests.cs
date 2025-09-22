using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Handlers;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Bank.Domain.Options;
using Bank.Domain.Services;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;

namespace Bank.Test.Application.CustomerHandlers
{
    [TestFixture]
    public class CreateCustomerCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private CreateCustomerCommandHandler _handler;
        private IPasswordService _passwordService;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                .Returns(_customerRepositoryMock.Object);

            var passwordOptions = Options.Create(new PasswordOptions
            {
                SaltSize = 16,
                KeySize = 32,
                Iterations = 1000,
                KeyClient = "12345678901234567890123456789012"
            });
            _passwordService = new PasswordService(passwordOptions);

            _handler = new CreateCustomerCommandHandler(_unitOfWorkMock.Object, _passwordService);
        }

        [Test]
        public async Task Handle_ShouldCreateCustomer_AndReturnId()
        {
            var command = new CreateCustomerCommand(
                Password: Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("secret".PadRight(16))),
                State: true,
                Name: "John Doe",
                Gender: Gender.Masculino,
                Age: 30,
                IdentificationNumber: "12345",
                Address: "Street 1",
                PhoneNumber: "555-1234"
            );

            // Mock del repositorio para asignar un Id al customer al agregar
            _customerRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Customer>()))
                .Callback<Customer>(c => c.Id = Guid.NewGuid()) // <- Genera un Id real
                .Returns(Task.CompletedTask)
                .Verifiable();

            _unitOfWorkMock
                .Setup(u => u.SaveChangeAsync())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.Data.Should().NotBeEmpty();

            _customerRepositoryMock.Verify(r => r.AddAsync(It.Is<Customer>(c =>
                !string.IsNullOrEmpty(c.Password) &&
                c.State == command.State &&
                c.Person.Name == command.Name
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.SaveChangeAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenExceptionThrown()
        {
            var command = new CreateCustomerCommand(
                Password: Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("secret".PadRight(16))),
                State: true,
                Name: "John Doe",
                Gender: Gender.Masculino,
                Age: 30,
                IdentificationNumber: "12345",
                Address: "Street 1",
                PhoneNumber: "555-1234"
            );

            _customerRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Customer>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error creating customer: Database error");
        }
    }
}
