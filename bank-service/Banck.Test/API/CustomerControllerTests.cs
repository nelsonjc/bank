using Bank.API.Controllers;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Commands;
using Bank.Application.CQRS.Customers.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Bank.Test.API
{
    [TestFixture]
    public class CustomerControllerTests
    {
        private Mock<ICommandDispatcher> _commandDispatcherMock;
        private Mock<IQueryDispatcher> _queryDispatcherMock;
        private CustomerController _controller;
        private CustomerDto _customer;

        [SetUp]
        public void Setup()
        {
            _commandDispatcherMock = new Mock<ICommandDispatcher>();
            _queryDispatcherMock = new Mock<IQueryDispatcher>();
            _controller = new CustomerController(_commandDispatcherMock.Object, _queryDispatcherMock.Object);

            _customer = new CustomerDto
            {
                IdCustomer = Guid.NewGuid(),
                Name = "John Doe",
                Gender = Gender.Masculino,
                GenderName = "Male",
                Age = 30,
                IdentificationNumber = "123456789",
                Address = "123 Main St",
                PhoneNumber = "555-1234",
                State = true,
                CreatedAt = DateTime.UtcNow,
                Accounts = new List<AccountDto>
                {
                    new AccountDto
                    {
                        IdAccount = Guid.NewGuid(),
                        Number = "ACC123",
                        Type = AccountType.Ahorro,
                        Balance = 1000m,
                        State = true,
                        CreatedAt = DateTime.UtcNow
                    }
                }
            };
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        private Customer CreateSampleCustomer()
        {
            return new Customer
            {
                Id = Guid.NewGuid(),
                Password = "secret",
                State = true,
                IdPerson = Guid.NewGuid(),
                Person = new Person
                {
                    Id = Guid.NewGuid(),
                    Name = "John Doe",
                    Gender = Gender.Masculino,
                    Age = 30,
                    IdentificationNumber = "123456789",
                    Address = "123 Street",
                    PhoneNumber = "555-1234"
                },
                Accounts = new List<Account>
                {
                    new Account { Id = Guid.NewGuid(), Number = "ACC123" }
                }
            };
        }

        [Test]
        public async Task GetById_ShouldReturnOk_WhenCustomerExists()
        {
            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetCustomerByIdQuery, Result<CustomerDto>>(It.IsAny<GetCustomerByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerDto>.Ok(_customer));

            var result = await _controller.GetById(_customer.IdCustomer, CancellationToken.None);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            var data = ok!.Value as Result<CustomerDto>;
            data!.Success.Should().BeTrue();
            data.Data.Should().BeEquivalentTo(_customer);
        }

        [Test]
        public async Task GetById_ShouldReturnNotFound_WhenCustomerDoesNotExist()
        {
            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetCustomerByIdQuery, Result<CustomerDto>>(It.IsAny<GetCustomerByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<CustomerDto>.Fail("Customer not found"));

            var result = await _controller.GetById(Guid.NewGuid(), CancellationToken.None);

            var notFound = result as NotFoundObjectResult;
            notFound.Should().NotBeNull();
            var data = notFound!.Value as Result<CustomerDto>;
            data!.Success.Should().BeFalse();
            data.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task GetAll_ShouldReturnOk_WithCustomers()
        {
            var customers = new List<CustomerDto> { _customer, _customer };

            _queryDispatcherMock
                .Setup(q => q.Dispatch<GetAllCustomersQuery, Result<IEnumerable<CustomerDto>>>(It.IsAny<GetAllCustomersQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IEnumerable<CustomerDto>>.Ok(customers));

            var result = await _controller.GetAll(CancellationToken.None);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            var data = ok!.Value as Result<IEnumerable<CustomerDto>>;
            data!.Success.Should().BeTrue();
            data.Data.Should().BeEquivalentTo(customers);
        }

        [Test]
        public async Task Create_ShouldReturnOk_WhenSuccess()
        {
            var command = new CreateCustomerCommand(
                Password: "secret",
                State: true,
                Name: "Jane Doe",
                Gender: Gender.Femenino,
                Age: 28,
                IdentificationNumber: "987654321",
                Address: "456 Avenue",
                PhoneNumber: "555-6789"
            );

            var customerId = Guid.NewGuid();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateCustomerCommand, Result<Guid>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Ok(customerId));

            var result = await _controller.Create(command, CancellationToken.None);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            var data = ok!.Value as Result<Guid>;
            data!.Success.Should().BeTrue();
            data.Data.Should().Be(customerId);
        }

        [Test]
        public async Task Create_ShouldReturnBadRequest_WhenFails()
        {
            var command = new CreateCustomerCommand(
                Password: "secret",
                State: true,
                Name: "Jane Doe",
                Gender: Gender.Femenino,
                Age: 28,
                IdentificationNumber: "987654321",
                Address: "456 Avenue",
                PhoneNumber: "555-6789"
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<CreateCustomerCommand, Result<Guid>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<Guid>.Fail("Error creating customer"));

            var result = await _controller.Create(command, CancellationToken.None);

            var badRequest = result as BadRequestObjectResult;
            badRequest.Should().NotBeNull();
            var data = badRequest!.Value as Result<Guid>;
            data!.Success.Should().BeFalse();
            data.Error.Should().Be("Error creating customer");
        }

        [Test]
        public async Task Update_ShouldReturnBadRequest_WhenIdMismatch()
        {
            var command = new UpdateCustomerCommand(
                Id: Guid.NewGuid(),
                Password: "newsecret",
                State: true,
                Name: "Updated Name",
                Gender: Gender.Masculino,
                Age: 35,
                IdentificationNumber: "111222333",
                Address: "New Street",
                PhoneNumber: "555-9999"
            );

            var result = await _controller.Update(Guid.NewGuid(), command, CancellationToken.None);

            var badRequest = result as BadRequestObjectResult;
            badRequest.Should().NotBeNull();
            badRequest!.Value.Should().Be("Id mismatch");
        }

        [Test]
        public async Task Update_ShouldReturnOkObjectResult_WithTrueData_WhenSuccess()
        {
            // Arrange
            var customer = CreateSampleCustomer();
            var command = new UpdateCustomerCommand(
                Id: customer.Id,
                Password: customer.Password,
                State: customer.State,
                Name: customer.Person.Name,
                Gender: customer.Person.Gender,
                Age: customer.Person.Age,
                IdentificationNumber: customer.Person.IdentificationNumber,
                Address: customer.Person.Address,
                PhoneNumber: customer.Person.PhoneNumber
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateCustomerCommand, Result<bool>>(It.IsAny<UpdateCustomerCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            // Act
            var result = await _controller.Update(customer.Id, command, CancellationToken.None);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull("Expected OkObjectResult");
            okResult.StatusCode.Should().Be(200);

            var responseData = okResult.Value as Result<bool>;
            responseData.Should().NotBeNull();
            responseData!.Data.Should().BeTrue();
            responseData.Success.Should().BeTrue();
            responseData.Error.Should().BeEmpty();
        }


        [Test]
        public async Task Update_ShouldReturnNotFound_WhenFails()
        {
            var customer = CreateSampleCustomer();
            var command = new UpdateCustomerCommand(
                Id: customer.Id,
                Password: customer.Password,
                State: customer.State,
                Name: customer.Person.Name,
                Gender: customer.Person.Gender,
                Age: customer.Person.Age,
                IdentificationNumber: customer.Person.IdentificationNumber,
                Address: customer.Person.Address,
                PhoneNumber: customer.Person.PhoneNumber
            );

            _commandDispatcherMock
                .Setup(c => c.Dispatch<UpdateCustomerCommand, Result<bool>>(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Customer not found"));

            var result = await _controller.Update(customer.Id, command, CancellationToken.None);

            var notFound = result as NotFoundObjectResult;
            notFound.Should().NotBeNull();
            var data = notFound!.Value as Result<bool>;
            data!.Success.Should().BeFalse();
            data.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task ChangeState_ShouldReturnOkObjectResult_WithTrueData_WhenSuccess()
        {
            // Arrange
            var customer = CreateSampleCustomer();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<ChangeCustomerStateCommand, Result<bool>>(It.IsAny<ChangeCustomerStateCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            // Act
            var result = await _controller.ChangeState(customer.Id, true, CancellationToken.None);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull("Expected OkObjectResult");
            okResult.StatusCode.Should().Be(200);

            var responseData = okResult.Value as Result<bool>;
            responseData.Should().NotBeNull();
            responseData!.Data.Should().BeTrue();
            responseData.Success.Should().BeTrue();
            responseData.Error.Should().BeEmpty();
        }


        [Test]
        public async Task ChangeState_ShouldReturnNotFound_WhenFails()
        {
            var customer = CreateSampleCustomer();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<ChangeCustomerStateCommand, Result<bool>>(It.IsAny<ChangeCustomerStateCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Customer not found"));

            var result = await _controller.ChangeState(customer.Id, true, CancellationToken.None);

            var notFound = result as NotFoundObjectResult;
            notFound.Should().NotBeNull();
            var data = notFound!.Value as Result<bool>;
            data!.Success.Should().BeFalse();
            data.Error.Should().Be("Customer not found");
        }

        [Test]
        public async Task Delete_ShouldReturnOkObjectResult_WithTrueData_WhenSuccess()
        {
            // Arrange
            var customer = CreateSampleCustomer();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<DeleteCustomerCommand, Result<bool>>(It.IsAny<DeleteCustomerCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Ok(true));

            // Act
            var result = await _controller.Delete(customer.Id, CancellationToken.None);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull("Expected OkObjectResult");
            okResult.StatusCode.Should().Be(200);

            var responseData = okResult.Value as Result<bool>;
            responseData.Should().NotBeNull();
            responseData!.Data.Should().BeTrue();
            responseData.Success.Should().BeTrue();
            responseData.Error.Should().BeEmpty();
        }


        [Test]
        public async Task Delete_ShouldReturnNotFound_WhenFails()
        {
            var customer = CreateSampleCustomer();

            _commandDispatcherMock
                .Setup(c => c.Dispatch<DeleteCustomerCommand, Result<bool>>(It.IsAny<DeleteCustomerCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Fail("Customer not found"));

            var result = await _controller.Delete(customer.Id, CancellationToken.None);

            var notFound = result as NotFoundObjectResult;
            notFound.Should().NotBeNull();
            var data = notFound!.Value as Result<bool>;
            data!.Success.Should().BeFalse();
            data.Error.Should().Be("Customer not found");
        }
    }
}
