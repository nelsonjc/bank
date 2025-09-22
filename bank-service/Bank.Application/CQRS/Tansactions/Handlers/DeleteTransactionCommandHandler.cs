using Bank.Application.Abstractions;
using Bank.Application.CQRS.Tansactions.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Tansactions.Handlers
{
    public class DeleteTransactionCommandHandler : ICommandHandler<DeleteTransactionCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTransactionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(DeleteTransactionCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(command.IdTransaction);
                if (transaction == null || transaction.IsDeleted)
                    return Result<bool>.Fail("Transaction not found");

                await _unitOfWork.TransactionRepository.DeleteAsync(command.IdTransaction);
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
