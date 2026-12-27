using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.Application.Specefication
{
    public class FilterProductsSpecification : BaseSpecification<Product>
    {
        public FilterProductsSpecification(
            decimal? minPrice,
            decimal? maxPrice,
            decimal? minRating,
            decimal? maxRating,
            string? color,
            int? categoryId)
            : base(product =>
                (!minPrice.HasValue || product.Price >= minPrice.Value)
                && (!maxPrice.HasValue || product.Price <= maxPrice.Value)
                && (!minRating.HasValue || product.Rating >= minRating.Value)
                && (!maxRating.HasValue || product.Rating <= maxRating.Value)
                && (color == null || product.Color == color)
                && (!categoryId.HasValue || product.CategoryId == categoryId.Value))
        {
            AddIncludeChain(query => query
                .Include(product => product.Reviews)
                .ThenInclude(review => review.user));
        }
    }
}
