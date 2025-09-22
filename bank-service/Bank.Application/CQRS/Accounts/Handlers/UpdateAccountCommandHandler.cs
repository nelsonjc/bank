using Bank.Application.Abstractions;
using Bank.Application.CQRS.Accounts.Commands;
using Bank.Domain.Common;
using Bank.Domain.Interfaces;

namespace Bank.Application.CQRS.Accounts.Handlers
{
    public class UpdateAccountCommandHandler : ICommandHandler<UpdateAccountCommand, Result<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAccountCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(UpdateAccountCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(command.IdCustomer);
                if (customer is null)
                    return Result<bool>.Fail("Customer not exists.");

                var account = await _unitOfWork.AccountRepository.GetByIdAsync(command.IdAccount);
                if (account == null)
                    return Result<bool>.Fail("Account not found");


                account.IdCustomer = command.IdCustomer;
                account.Number = command.Number;
                account.AccountType = command.AccountType;
                account.OpeningBalance = command.OpeningBalance;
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
