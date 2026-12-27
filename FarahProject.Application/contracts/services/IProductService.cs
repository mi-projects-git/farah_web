using FarahProject.Application.Dtos;
using StockManagment.Application.common;

namespace FarahProject.Application.contracts.services
{
    public interface IProductService
    {
        Task<Result<CreateProductResponseDto>> CreateProductAsync(CreateProductRequestDto request, CancellationToken cancellationToken);
        Task<Result<BestSellerProductDto>> GetBestSellerProductsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
        Task<Result<ProductWithReviewsDto>> GetAllProductsWithReviewsAsync(CancellationToken cancellationToken);
        Task<Result<ProductWithReviewsDto>> SearchProductsAsync(string searchTerm, CancellationToken cancellationToken);
        Task<Result<ProductWithReviewsDto>> GetRandomProductAsync(
            decimal? minPrice,
            decimal? maxPrice,
            decimal? minRating,
            decimal? maxRating,
            string? color,
            int? categoryId,
            CancellationToken cancellationToken);
    }
}
