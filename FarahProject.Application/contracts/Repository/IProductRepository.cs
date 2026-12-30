using FarahProject.Domain.Entity;

namespace FarahProject.Application.contracts.Repository
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
