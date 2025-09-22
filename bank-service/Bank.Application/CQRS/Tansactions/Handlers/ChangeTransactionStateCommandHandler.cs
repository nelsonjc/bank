using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class ChangeTransactionStateCommandHandler : ICommandHandler<ChangeTransactionStateCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChangeTransactionStateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(ChangeTransactionStateCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(command.Id);
                if (transaction == null)
                    return Result<bool>.Fail("Transaction not found");

                transaction.State = command.State;

                _unitOfWork.TransactionRepository.Update(transaction);
                await _unitOfWork.SaveChangeAsync();
                return Result<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail(ex.Message);
            }
        }
    }

}
