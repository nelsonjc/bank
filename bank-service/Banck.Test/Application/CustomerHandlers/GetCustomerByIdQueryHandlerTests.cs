using Bank.Application.CQRS.Customers.Handlers;
using Bank.Application.CQRS.Customers.Queries;
using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Bank.Test.Handlers;
using FluentAssertions;
using Moq;

namespace Bank.Test.Application.CustomerHandlers
{
    [TestFixture]
    public class GetCustomerByIdQueryHandlerTests : TestBase
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private GetCustomerByIdQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            // Configuramos que UnitOfWork devuelva el mock del repositorio
            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                           .Returns(_customerRepositoryMock.Object);

            _handler = new GetCustomerByIdQueryHandler(_unitOfWorkMock.Object, Mapper);
        }

        [Test]
        public async Task Handle_ShouldReturnCustomer_WhenExists()
        {
            // Arrange
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Password = "secret",
                State = true,
                CreatedAt = DateTime.UtcNow,
                Person = new Person
                {
                    Name = "John Doe",
                    Gender = Gender.Masculino,
                    Age = 35,
                    IdentificationNumber = "12345",
                    Address = "Some Street",
                    PhoneNumber = "555-1234"
                },
                Accounts = new List<Account>()
            };

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<string[]>()))
                .ReturnsAsync(customer);

            // Act
            var result = await _handler.Handle(new GetCustomerByIdQuery(customer.Id), CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            var dto = result.Data;

            dto.IdCustomer.Should().Be(customer.Id);
            dto.Name.Should().Be(customer.Person.Name);
            dto.Gender.Should().Be(customer.Person.Gender);
            dto.GenderName.Should().Be(customer.Person.Gender.ToString());
            dto.Age.Should().Be(customer.Person.Age);
            dto.IdentificationNumber.Should().Be(customer.Person.IdentificationNumber);
            dto.Address.Should().Be(customer.Person.Address);
            dto.PhoneNumber.Should().Be(customer.Person.PhoneNumber);
            dto.State.Should().Be(customer.State);
            dto.Accounts.Should().BeEmpty();
        }


        [Test]
        public async Task Handle_ShouldReturnFail_WhenCustomerNotFound()
        {
            var id = Guid.NewGuid();

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<string[]>()))
                .ReturnsAsync((Customer)null);

            var result = await _handler.Handle(new GetCustomerByIdQuery(id), CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenExceptionThrown()
        {
            var id = Guid.NewGuid();

            _customerRepositoryMock
                .Setup(r => r.GetByIdAsync(id, It.IsAny<string[]>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _handler.Handle(new GetCustomerByIdQuery(id), CancellationToken.None);

            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error retrieving customer: Database error");
        }
    }
}
