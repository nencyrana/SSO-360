namespace Crosslog.Crossdesk360.Common.Abstractions
{
    public interface IRepository
    {
        Task<TEntity?> GetByIdAsync<TEntity>(int id)
            where TEntity : class;

        IQueryable<TEntity> GetQuery<TEntity>()
            where TEntity : class;

        Task<IEnumerable<TEntity>> GetAllAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class;

        Task AddAsync<TEntity>(TEntity entity,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task UpdateAsync<TEntity>(TEntity entity,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task DeleteAsync<TEntity>(int id,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task RemoveAsync<TEntity>(TEntity entity,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task RemoveRangeAsync<TEntity>(IEnumerable<TEntity> entities,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;

        Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action,
            CancellationToken cancellationToken = default);

        Task ExecuteInTransactionAsync(Func<Task> action,
            CancellationToken cancellationToken = default);

        IQueryable<T> GetSqlQuery<T>(string sql,
            params object[] parameters);

        Task SaveChangesAsync(CancellationToken ctx = default);

        Task UpdateRangeAsync<TEntity>(IEnumerable<TEntity> entities,
            bool saveChanges = true,
            CancellationToken cancellationToken = default)
            where TEntity : class;
        Task<int> ExecuteSqlAsync(string sql, params object[] parameters);
    }
}
