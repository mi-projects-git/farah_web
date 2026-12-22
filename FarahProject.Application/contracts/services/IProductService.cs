using FarahProject.Application.Dtos;
using StockManagment.Application.common;

namespace FarahProject.Application.contracts.services
{
    public interface IProductService
    {
        Task<Result<CreateProductResponseDto>> CreateProductAsync(CreateProductRequestDto request, CancellationToken cancellationToken);
        Task<Result<PagedBestSellerProductsResponseDto>> GetBestSellerProductsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
        Task<Result<IReadOnlyList<ProductWithReviewsDto>>> GetAllProductsWithReviewsAsync(CancellationToken cancellationToken);
        Task<Result<IReadOnlyList<ProductWithReviewsDto>>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken);
    }
}
