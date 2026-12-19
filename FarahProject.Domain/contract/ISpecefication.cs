using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace FarahProject.Domain.contract
{
    public interface ISpecification<TEntity> where TEntity : class
    {
        List<Expression<Func<TEntity, object>>> 
            Includes { get; }
        Expression<Func<TEntity, bool>>? Criteria { get; }
        IReadOnlyList<Func<IQueryable<TEntity>, IQueryable<TEntity>>> IncludeChains { get; }
        Expression<Func<TEntity, object>>? OrderBy { get; }
        Expression<Func<TEntity, object>>? OrderByDescending { get; }

        [Obsolete("Use OrderByDescending instead.")]
        Expression<Func<TEntity, object>>? OrderByDecending { get; }

        int Skip { get; }
        int Take { get; }
        bool IsPagingEnabled { get; }
    }
}
