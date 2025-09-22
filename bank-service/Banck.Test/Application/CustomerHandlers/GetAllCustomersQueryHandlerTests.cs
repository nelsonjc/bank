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
    public class GetAllCustomersQueryHandlerTests : TestBase
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IRepository<Customer, Guid>> _customerRepositoryMock;
        private GetAllCustomersQueryHandler _handler;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _customerRepositoryMock = new Mock<IRepository<Customer, Guid>>();

            _unitOfWorkMock.Setup(u => u.CustomerRepository)
                           .Returns(_customerRepositoryMock.Object);

            _handler = new GetAllCustomersQueryHandler(_unitOfWorkMock.Object, Mapper);
        }

        [Test]
        public async Task Handle_ShouldReturnAllCustomers()
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Password = "123",
                    State = true,
                    CreatedAt = DateTime.UtcNow,
                    Person = new Person { Name = "Alice", Gender = Gender.Femenino, Age = 25, IdentificationNumber = "111", Address = "Addr1", PhoneNumber = "123" }
                },
                new Customer
                {
                    Id = Guid.NewGuid(),
                    Password = "456",
                    State = false,
                    CreatedAt = DateTime.UtcNow,
                    Person = new Person { Name = "Bob", Gender = Gender.Masculino, Age = 30, IdentificationNumber = "222", Address = "Addr2", PhoneNumber = "456" }
                }
            };

            _customerRepositoryMock
                 .Setup(r => r.GetAllAsync())
                 .ReturnsAsync(customers);

            // Act
            var result = await _handler.Handle(new GetAllCustomersQuery(), CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().AllSatisfy(dto =>
            {
                var match = customers.FirstOrDefault(c => c.Id == dto.IdCustomer);
                match.Should().NotBeNull();
                dto.Name.Should().Be(match.Person.Name);
                dto.Gender.Should().Be(match.Person.Gender);
                dto.Age.Should().Be(match.Person.Age);
                dto.IdentificationNumber.Should().Be(match.Person.IdentificationNumber);
                dto.Address.Should().Be(match.Person.Address);
                dto.PhoneNumber.Should().Be(match.Person.PhoneNumber);
                dto.State.Should().Be(match.State);
            });
        }

        [Test]
        public async Task Handle_ShouldReturnFail_WhenExceptionThrown()
        {
            // Arrange
            _customerRepositoryMock
                .Setup(r => r.GetAllAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _handler.Handle(new GetAllCustomersQuery(), CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Data.Should().BeNull();
            result.Error.Should().Contain("Error retrieving customers: Database error");
        }

    }
}
