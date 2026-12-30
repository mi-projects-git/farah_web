using FarahProject.Application.contracts.Repository;
using FarahProject.Domain.Entity;
using FarahProject.infrastructure.Data.DBContext;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.infrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Product>()
                .AsNoTracking()
                .Include(product => product.Reviews)
                .ThenInclude(review => review.user)
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
        }
    }
}
