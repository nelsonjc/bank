using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Customers.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Customers.Handlers
{
    public class GetAllCustomersQueryHandler : IQueryHandler<GetAllCustomersQuery, Result<IEnumerable<CustomerDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllCustomersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<CustomerDto>>> Handle(GetAllCustomersQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var customers = await _unitOfWork.CustomerRepository.GetAllAsync("Person");
                var result = _mapper.Map<List<CustomerDto>>(customers);
                return Result<IEnumerable<CustomerDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<CustomerDto>>.Fail($"Error retrieving customers: {ex.Message}");
            }
        }
    }
}
