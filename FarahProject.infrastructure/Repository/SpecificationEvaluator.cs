using FarahProject.Domain.contract;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.infrastructure.Repository
{
    public static class SpecificationEvaluator<TEntity>
        where TEntity : class
    {
        public static IQueryable<TEntity> GetQuery(
            IQueryable<TEntity> inputQuery,
            ISpecification<TEntity> specification)
        {
            var query = inputQuery;

            if (specification.Criteria is not null)
                query = query.Where(specification.Criteria);

            foreach (var includeExpression in specification.Includes)
                query = query.Include(includeExpression);
            foreach (var includeChain in specification.IncludeChains)
            {
                query = includeChain(query);
            }

            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy);
            else if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending);

            if (specification.IsPagingEnabled)
                query = query.Skip(specification.Skip).Take(specification.Take);

            return query;
        }
    }
}
