using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class GetAllAccountsQueryHandler : IQueryHandler<GetAllAccountsQuery, Result<IEnumerable<AccountDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllAccountsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<AccountDto>>> Handle(GetAllAccountsQuery query, CancellationToken cancellationToken)
        {
            var accounts = await _unitOfWork.AccountRepository.GetAllAsync(["Customer", "Customer.Person"]);
            return Result<IEnumerable<AccountDto>>.Ok(_mapper.Map<IEnumerable<AccountDto>>(accounts));
        }
    }
}
