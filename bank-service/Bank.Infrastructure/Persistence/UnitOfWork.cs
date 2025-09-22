using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Bank.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private IDbContextTransaction _transaction;


        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public IRepository<Account, Guid> AccountRepository => new Repository<Account, Guid>(_dbContext);
        public IRepository<Customer, Guid> CustomerRepository => new Repository<Customer, Guid>(_dbContext);
        public IRepository<Transaction, Guid> TransactionRepository => new Repository<Transaction, Guid>(_dbContext);


        #region Methods
        public async Task BeginTransactionAsync()
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync();
        }
        public async Task CommitAsync() => await _transaction.CommitAsync();
        public async Task RollbackAsync() => await _transaction?.RollbackAsync();
        public async Task SaveChangeAsync() => await _dbContext.SaveChangesAsync();
        public async void Dispose()
        {
            _dbContext?.Dispose();

            if (_dbContext != null)
            {
                await _dbContext.DisposeAsync();
                GC.SuppressFinalize(this);
            }
        }
        #endregion
    }
}
