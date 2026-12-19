using FarahProject.Application.contracts.Repository;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Data.DBContext;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.infrastructure.Repository
{
    public class GenericRepository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        private readonly ApplicationDBContext _context;

        public GenericRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<TEntity>().FindAsync(new[] { id }, cancellationToken);
        }

        public async Task<TEntity?> GetEntityWithSpecAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default)
        {
            return await SpecificationEvaluator<TEntity>
                .GetQuery(_context.Set<TEntity>().AsNoTracking(), specification)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TEntity>> ListAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default)
        {
            var entities = await SpecificationEvaluator<TEntity>
                .GetQuery(_context.Set<TEntity>().AsNoTracking(), specification)
                .ToListAsync(cancellationToken);

            return entities;
        }

        public async Task<IReadOnlyList<TEntity>> ListAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Set<TEntity>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<int> CountAsync(
            ISpecification<TEntity> specification,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Set<TEntity>().AsQueryable();

            if (specification.Criteria is not null)
                query = query.Where(specification.Criteria);

            return await query.CountAsync(cancellationToken);
        }

        public void InsertData(TEntity entity, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().Add(entity);
        }

        public void UpdateData(TEntity entity, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().Update(entity);
        }

        public void DeleteData(TEntity entity, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public void InsertRangeData(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().AddRange(entities);
        }

        public void UpdateRangeData(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().UpdateRange(entities);
        }

        public void DeleteRangeData(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().RemoveRange(entities);
        }
    }
}
