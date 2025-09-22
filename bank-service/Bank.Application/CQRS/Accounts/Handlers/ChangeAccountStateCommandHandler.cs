using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class ChangeAccountStateCommandHandler : ICommandHandler<ChangeAccountStateCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChangeAccountStateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(ChangeAccountStateCommand command, CancellationToken cancellationToken)
        {
            try
            {
                if (command.Id == Guid.Empty)
                    return Result<bool>.Fail("Invalid account Id.");

                var account = await _unitOfWork.AccountRepository.GetByIdAsync(command.Id);

                if (account == null)
                    return Result<bool>.Fail("Account not found.");

                account.State = command.State;

                _unitOfWork.AccountRepository.Update(account);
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
