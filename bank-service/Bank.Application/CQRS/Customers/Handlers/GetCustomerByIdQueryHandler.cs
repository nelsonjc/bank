using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, Result<CustomerDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var customerDb = await _unitOfWork.CustomerRepository.GetByIdAsync(query.Id, ["Person", "Accounts"]);

                if (customerDb == null)
                    return Result<CustomerDto>.Fail("Customer not found");
                
                var customerDto = _mapper.Map<CustomerDto>(customerDb);
                return Result<CustomerDto>.Ok(customerDto);

            }
            catch (Exception ex)
            {
                return Result<CustomerDto>.Fail($"Error retrieving customer: {ex.Message}");
            }
        }
    }
}
