using Bank.Domain.Entities;

namespace Bank.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Account, Guid> AccountRepository { get; }
        IRepository<Customer, Guid> CustomerRepository { get; }
        IRepository<Transaction, Guid> TransactionRepository { get; }

        #region Methods
        Task SaveChangeAsync();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        #endregion
    }
}
