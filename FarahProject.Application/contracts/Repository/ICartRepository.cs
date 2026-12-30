using FarahProject.Domain.Entity;
using StockManagment.Application.common;

namespace FarahProject.Domain.contract
{
    public interface ICartRepository
    {
        Task<Result<Cart>> GetAsync(string userId);

        Task<Result<Cart>> SaveAsync(Cart cart);

        Task<Result> DeleteAsync(string userId);
    }
}
