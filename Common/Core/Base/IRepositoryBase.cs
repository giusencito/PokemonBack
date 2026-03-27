using Microsoft.EntityFrameworkCore.Storage;

using System.Linq.Expressions;


namespace Common.Core.Base
{
    public interface IRepositoryBase<T> where T : EntityBase
    {
        Task<IDbContextTransaction> BeginTransactionAsync();

        Task<IReadOnlyList<T>> GetAllAsync();

        Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate);

        Task<T> GetEntityAsync(Expression<Func<T, bool>> predicate = null,
            List<Expression<Func<T, object>>> includes = null,
            bool disableTracking = true);
        Task<TResult> GetProjectedAsync<TResult>(Expression<Func<T, bool>> predicate,
        Expression<Func<T, TResult>> selector, bool disableTracking = true);

        Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate = null,
                                       Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                                       List<Expression<Func<T, object>>> includes = null,
                                       bool disableTracking = true);
        Task<IReadOnlyList<TResult>> GetProjectedListAsync<TResult>(Expression<Func<T, bool>> predicate,
        Expression<Func<T, TResult>> selector,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        bool disableTracking = true);
        Task<T> GetByIdAsync(Guid id);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(List<T> entities);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<int> GetCountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> GetBooleanAsync(Expression<Func<T, bool>> predicate);
        Task UpdateRangeAsync(List<T> entities);
        T Detach(T entity);
    }
}
