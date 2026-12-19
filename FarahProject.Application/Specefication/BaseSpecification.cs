using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace FarahProject.Domain.contract
{
    public abstract class BaseSpecification<TEntity> : ISpecification<TEntity>
        where TEntity : class
    {
        protected BaseSpecification()
        {
        }

        protected BaseSpecification(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }

        public List<Expression<Func<TEntity, object>>> Includes { get; } = new();
        public Expression<Func<TEntity, bool>>? Criteria { get; protected set; }
        public Expression<Func<TEntity, object>>? OrderBy { get; protected set; }
        public Expression<Func<TEntity, object>>? OrderByDescending { get; protected set; }
        private readonly List<Func<IQueryable<TEntity>, IQueryable<TEntity>>> _includeChains = new();

        public IReadOnlyList<Func<IQueryable<TEntity>, IQueryable<TEntity>>> IncludeChains
            => _includeChains;

        protected void AddIncludeChain(
            Func<IQueryable<TEntity>, IQueryable<TEntity>> includeChain)
        {
            ArgumentNullException.ThrowIfNull(includeChain);
            _includeChains.Add(includeChain);
        }

        [Obsolete("Use OrderByDescending instead.")]
        public Expression<Func<TEntity, object>>? OrderByDecending
            => OrderByDescending;

        public int Skip { get; private set; }
        public int Take { get; private set; }
        public bool IsPagingEnabled { get; private set; }

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        protected void ApplyCriteria(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }

        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
        }

        protected void ApplyPaging(int skip, int take)
        {
            if (skip < 0)
                throw new ArgumentOutOfRangeException(nameof(skip));

            if (take < 0)
                throw new ArgumentOutOfRangeException(nameof(take));

            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }
    }
}
