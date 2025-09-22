using AutoMapper;
using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Queries;
using Bank.Application.DTOs;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class GetTransactionByIdQueryHandler : IQueryHandler<GetTransactionByIdQuery, Result<TransactionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTransactionByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<TransactionDto>> Handle(GetTransactionByIdQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(query.IdTransaction, ["Account", "Account.Customer", "Account.Customer.Person"]);
                if (transaction == null || transaction.IsDeleted)
                    return Result<TransactionDto>.Fail("Transaction not found");

                return Result<TransactionDto>.Ok(_mapper.Map<TransactionDto>(transaction));
            }
            catch (Exception ex)
            {
                return Result<TransactionDto>.Fail(ex.Message);
            }
        }
    }
}
