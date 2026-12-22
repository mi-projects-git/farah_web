using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.Application.Specefication
{
    public class GetAllProductsSpecification : BaseSpecification<Product>
    {
        public GetAllProductsSpecification()
        {
            AddIncludeChain(query => query
                .Include(product => product.Reviews)
                .ThenInclude(review => review.user));
            AddOrderByDescending(product => product.CreateAt);
        }
    }
}
