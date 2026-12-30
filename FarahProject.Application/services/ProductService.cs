using AutoMapper;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using FarahProject.Application.Specefication;
using FarahProject.Domain.Entity;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Configutations;
using StockManagment.Application.common;
using FarahProject.Application.contracts.Repository;

namespace FarahProject.Application.services
{
    public class ProductService : IProductService
    {
        private static readonly object RandomProductLock = new();
        private static readonly Dictionary<string, Guid> LastSelectedProductIds = new();

        private readonly IUniteWork _unitOfWork;
        private readonly IImageRepo _imageRepo;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(
            IUniteWork unitOfWork,
            IImageRepo imageRepo,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _imageRepo = imageRepo;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<Result<CreateProductResponseDto>> CreateProductAsync(
            CreateProductRequestDto request,
            CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.GetRepository<Category>()
                .GetByIdAsync(request.CategoryId, cancellationToken);
            if (category is null)
            {
                return Result<CreateProductResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Category not found."));
            }
            var imageUrl = await _imageRepo.SaveImageAsync(request.ImageUrl , "Products");
            if (string.IsNullOrEmpty(imageUrl))
            {
                return Result<CreateProductResponseDto>.Failure(
                    Error.Failure("ErrorType.BadRequest", "Failed to save product image."));
            }
            var product = new Product
            {
                Id = Guid.NewGuid(),
                NameOfProduct = request.NameOfProduct,
                Description = request.Description,
                Price = request.Price,
                Color = request.Color.Trim(),
                Rating = request.Rating,
                ImageUrl = imageUrl,
                Quantity = request.Quantity,
                CategoryId = request.CategoryId,
                IsAvailable = true
            };

            _unitOfWork.GetRepository<Product>().InsertData(product, cancellationToken);
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (saveResult == 0)
            {
                return Result<CreateProductResponseDto>.Failure(
                    Error.Failure("ErrorType.BadRequest", "Failed to create product."));
            }

            var response = new CreateProductResponseDto
            {
                Id = product.Id,
                NameOfProduct = product.NameOfProduct,
                Description = product.Description,
                Price = product.Price,
                Color = product.Color,
                Rating = product.Rating,
                ImageUrl = product.ImageUrl,
                Quantity = product.Quantity,
                IsAvailable = product.IsAvailable,
                CategoryId = product.CategoryId
            };

            return Result<CreateProductResponseDto>.Success(response);
        }

        public async Task<Result<ProductWithReviewsDto>> GetProductByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product is null)
            {
                return Result<ProductWithReviewsDto>.Failure(
                    Error.NotFound("Product.NotFound", "Product not found."));
            }

            return Result<ProductWithReviewsDto>.Success(_mapper.Map<ProductWithReviewsDto>(product));
        }

        public async Task<Result<BestSellerProductDto>> GetBestSellerProductsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            if (pageNumber < 1 || pageSize < 1 || (long)(pageNumber - 1) * pageSize > int.MaxValue)
            {
                return Result<BestSellerProductDto>.Failure(
                    Error.Validation("ErrorType.Validation", "Page number and page size must be positive and within the supported range."));
            }

            var products = await _unitOfWork.GetRepository<Product>()
                .ListAsync(new GetBestSellerSpacification(pageNumber, pageSize), cancellationToken);
            if (products.Count == 0)
            {
                return Result<BestSellerProductDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "No matching product was found."));
            }

            var product = SelectRandomProduct(products, nameof(GetBestSellerProductsAsync));
            var response = new BestSellerProductDto
            {
                Id = product.Id,
                NameOfProduct = product.NameOfProduct,
                Description = product.Description,
                Price = product.Price,
                Color = product.Color,
                Rating = product.Rating,
                ImageUrl = product.ImageUrl,
                CountOfSell = product.CountOfSell,
                Quantity = product.Quantity,
                IsAvailable = product.IsAvailable,
                CategoryId = product.CategoryId
            };

            return Result<BestSellerProductDto>.Success(response);
        }

        public async Task<Result<IReadOnlyList<ProductWithReviewsDto>>> GetAllProductsWithReviewsAsync(
            CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .ListAsync(new GetAllProductsSpecification(), cancellationToken);
            var response = _mapper.Map<IReadOnlyList<ProductWithReviewsDto>>(products);

            return Result<IReadOnlyList<ProductWithReviewsDto>>.Success(response);
        }

        public async Task<Result<ProductWithReviewsDto>> SearchProductsAsync(
            string searchTerm,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Result<ProductWithReviewsDto>.Failure(
                    Error.Validation("Product.SearchTermRequired", "Search term cannot be empty."));
            }

            return await GetRandomProductWithReviewsAsync(
                new SearchProductsSpecification(searchTerm.Trim()), nameof(SearchProductsAsync), cancellationToken);
        }

        public async Task<Result<ProductWithReviewsDto>> GetRandomProductAsync(
            decimal? minPrice,
            decimal? maxPrice,
            decimal? minRating,
            decimal? maxRating,
            string? color,
            int? categoryId,
            CancellationToken cancellationToken)
        {
            if ((minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                || (minRating.HasValue && maxRating.HasValue && minRating > maxRating)
                || (categoryId.HasValue && categoryId <= 0))
            {
                return Result<ProductWithReviewsDto>.Failure(
                    Error.Validation("Product.InvalidFilters", "Filter ranges must be valid and category ID must be positive."));
            }

            var normalizedColor = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
            var specification = new FilterProductsSpecification(
                minPrice, maxPrice, minRating, maxRating, normalizedColor, categoryId);

            return await GetRandomProductWithReviewsAsync(
                specification, nameof(GetRandomProductAsync), cancellationToken);
        }

        private async Task<Result<ProductWithReviewsDto>> GetRandomProductWithReviewsAsync(
            ISpecification<Product> specification,
            string selectionKey,
            CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .ListAsync(specification, cancellationToken);
            if (products.Count == 0)
            {
                return Result<ProductWithReviewsDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "No matching product was found."));
            }

            var product = SelectRandomProduct(products, selectionKey);
            return Result<ProductWithReviewsDto>.Success(_mapper.Map<ProductWithReviewsDto>(product));
        }

        private static Product SelectRandomProduct(IReadOnlyList<Product> products, string selectionKey)
        {
            lock (RandomProductLock)
            {
                var previousProductId = LastSelectedProductIds.GetValueOrDefault(selectionKey);
                var candidates = products.Count > 1
                    ? products.Where(product => product.Id != previousProductId).ToArray()
                    : products;
                var selectedProduct = candidates[Random.Shared.Next(candidates.Count)];
                LastSelectedProductIds[selectionKey] = selectedProduct.Id;
                return selectedProduct;
            }
        }

        public async Task<Result<IReadOnlyList<ProductWithReviewsDto>>> GetAllProductSortedByPrice(CancellationToken cancellationToken)
        {
            var SortedProducts = await _unitOfWork.GetRepository<Product>().ListAsync(new SpecificationOfProductSortByPrice());
            return Result< IReadOnlyList < ProductWithReviewsDto >>.Success(_mapper.Map<IReadOnlyList<ProductWithReviewsDto>>(SortedProducts));
        }
    }
}
