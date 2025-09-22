using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class DeleteAccountCommandHandler : ICommandHandler<DeleteAccountCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAccountCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(DeleteAccountCommand command, CancellationToken cancellationToken)
        {
            try
            {
                if (command.Id == Guid.Empty)
                    return Result<bool>.Fail("Invalid account Id.");

                var account = await _unitOfWork.AccountRepository.GetByIdAsync(command.Id);

                if (account == null)
                    return Result<bool>.Fail("Account not found.");

                await _unitOfWork.AccountRepository.DeleteAsync(command.Id);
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
