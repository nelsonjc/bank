using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class GetAccountByIdQueryHandler : IQueryHandler<GetAccountByIdQuery, Result<AccountDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAccountByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<AccountDto>> Handle(GetAccountByIdQuery query, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.AccountRepository.GetByIdAsync(query.Id, ["Customer", "Customer.Person"]);


            if (account != null) { 
                var result = _mapper.Map<AccountDto>(account);
                return Result<AccountDto>.Ok(result);
            }

            return Result<AccountDto>.Fail("Account not found");
        }
    }
}
