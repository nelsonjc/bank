using Bank.Domain.Entities;
using Bank.Domain.Interfaces;
using Bank.Domain.Queries;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bank.Infrastructure.Persistence
{
    public class Repository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly ApplicationDbContext _context;
        internal readonly DbSet<TEntity> _entities;

        /// <summary>
        /// Constructor for the Repository class.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="claimsToken"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _entities = context.Set<TEntity>();
        }

        /// <summary>
        /// Method to add a new entity to the repository.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AddAsync(TEntity entity) => await _entities.AddAsync(entity);

        /// <summary>
        /// Method to count the number of entities in the repository.
        /// </summary>
        /// <param name="showAll"></param>
        /// <returns></returns>
        public async Task<long> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
        {
            IQueryable<TEntity> query = _entities
                .Where(x => !x.IsDeleted);

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.LongCountAsync();
        }

        /// <summary>
        /// Method to delete an entity from the repository.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public async Task DeleteAsync(TKey id)
        {
            var entity = await _entities.FindAsync(id);

            if (entity != null)
            {
                entity.IsDeleted = true;
                entity.UpdatedAt = DateTime.UtcNow;
                _entities.Update(entity);
            }
            else
            {
                throw new KeyNotFoundException($"No entity {nameof(entity)} found with ID: {id}");
            }
        }

        /// <summary>
        /// Method to find entities based on a condition and includes.
        /// </summary>
        /// <param name="where"></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes)
        {
            IQueryable<TEntity> query = _entities.Where(x => !x.IsDeleted);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Method to get all entities from the repository.
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<TEntity>> GetAllAsync(params string[] includes) 
        {
            IQueryable<TEntity> query = _entities.Where(x => !x.IsDeleted);

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        /// <summary>
        /// Method to get an entity by its ID with optional includes.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        public async Task<TEntity> GetByIdAsync(TKey id, params string[] includes)
        {
            IQueryable<TEntity> query = _entities.Where(x => !x.IsDeleted);

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return await query.FirstOrDefaultAsync(x => x.Id!.Equals(id));
        }

        /// <summary>
        /// Method to get a paginated list of entities based on the provided query parameters.
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<PagedList<TEntity>> GetPaged(ParameterQuery<TEntity> query)
        {
            List<TEntity> infoResult = new List<TEntity>();
            int totalItems = 0;

            if (query != null)
            {
                query.OrderBy ??= x => x.CreatedAt;

                IQueryable<TEntity> queryContext = _entities.Where(x => !x.IsDeleted);

                //Filtros
                if (query.Where != null)
                    queryContext = queryContext.Where(query.Where);

                //Includes
                if (query.Includes != null && query.Includes.Length > 0)
                {
                    foreach (var include in query.Includes)
                    {
                        queryContext = queryContext.Include(include);
                    }
                }

                var records = await queryContext.ToListAsync();
                totalItems = records.Count;

                //Ordenamiento
                queryContext = query.OrderAsc.Value ? queryContext.OrderBy(query.OrderBy) : queryContext.OrderByDescending(query.OrderBy);

                //paginación
                infoResult = await queryContext
                    .Skip((query.PageNumber.Value - 1) * query.RowsOfPage.Value)
                    .Take(query.RowsOfPage.Value)
                    .ToListAsync();
            }

            return new PagedList<TEntity>(infoResult, totalItems, query.PageNumber.Value, query.RowsOfPage.Value);
        }

        /// <summary>
        /// Method to update an existing entity in the repository.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void Update(TEntity entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            _entities.Update(entity);
        }
    }
}
