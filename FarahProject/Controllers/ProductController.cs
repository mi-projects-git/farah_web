using AcadmyCourses.IDentity.Api.Controllers;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FarahProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseApiController
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromForm] CreateProductRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _productService.CreateProductAsync(request, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductsWithReviews(CancellationToken cancellationToken)
        {
            var result = await _productService.GetAllProductsWithReviewsAsync(cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _productService.GetProductByIdAsync(id, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts(
            [FromQuery] string searchTerm,
            CancellationToken cancellationToken)
        {
            var result = await _productService.SearchProductsAsync(searchTerm, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("random")]
        public async Task<IActionResult> GetRandomProduct(
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] decimal? minRating,
            [FromQuery] decimal? maxRating,
            [FromQuery] string? color,
            [FromQuery] int? categoryId,
            CancellationToken cancellationToken)
        {
            var result = await _productService.GetRandomProductAsync(
                minPrice,
                maxPrice,
                minRating,
                maxRating,
                color,
                categoryId,
                cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("best-sellers")]
        public async Task<IActionResult> GetBestSellerProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await _productService.GetBestSellerProductsAsync(
                pageNumber,
                pageSize,
                cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("SortedProducts")]
        public async Task<IActionResult> GetAllProductSortedByPrice(CancellationToken cancellationToken)
        {
            var result = await _productService.GetAllProductSortedByPrice(cancellationToken);
            return HandleResult(result);
        }
    }
}
