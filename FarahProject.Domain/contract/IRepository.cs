using FarahProject.Domain.contract;

namespace FarahProject.Application.contracts.Repository
{
    public interface IRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
        Task<TEntity?> GetEntityWithSpecAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> ListAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> ListAllAsync(CancellationToken cancellationToken = default);
        Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);
        void InsertData(TEntity entity , CancellationToken cancellationToken = default);
        void UpdateData(TEntity entity, CancellationToken cancellationToken = default);
        void DeleteData(TEntity entity, CancellationToken cancellationToken = default);
        void InsertRangeData(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
        void UpdateRangeData( IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
        void DeleteRangeData(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    }
}
