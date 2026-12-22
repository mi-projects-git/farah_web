using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.Application.Specefication
{
    public class SearchProductsSpecification : BaseSpecification<Product>
    {
        public SearchProductsSpecification(string searchTerm)
            : base(product => product.NameOfProduct.Contains(searchTerm)
                || product.Description.Contains(searchTerm))
        {
            AddIncludeChain(query => query
                .Include(product => product.Reviews)
                .ThenInclude(review => review.user));
            AddOrderByDescending(product => product.CreateAt);
        }
    }
}
