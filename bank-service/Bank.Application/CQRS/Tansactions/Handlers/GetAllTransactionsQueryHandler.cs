using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class GetAllTransactionsQueryHandler : IQueryHandler<GetAllTransactionsQuery, Result<IEnumerable<TransactionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllTransactionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<TransactionDto>>> Handle(GetAllTransactionsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var transactions = await _unitOfWork.TransactionRepository.GetAllAsync(["Account", "Account.Customer", "Account.Customer.Person"]);
                var result = _mapper.Map<List<TransactionDto>>(transactions);
                return Result<IEnumerable<TransactionDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TransactionDto>>.Fail(ex.Message);
            }
        }
    }
}
