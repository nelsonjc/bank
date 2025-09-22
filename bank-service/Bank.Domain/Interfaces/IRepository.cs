using Bank.Domain.Entities;
using Bank.Domain.Queries;
using System.Linq.Expressions;

namespace Bank.Domain.Interfaces
{
    public interface IRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task AddAsync(TEntity entity);
        Task<TEntity> GetByIdAsync(TKey id, params string[] includes);
        Task<IEnumerable<TEntity>> GetAllAsync(params string[] includes);
        void Update(TEntity entity);
        Task DeleteAsync(TKey id);
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes);
        Task<PagedList<TEntity>> GetPaged(ParameterQuery<TEntity> query);
        Task<long> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);
    }
}
