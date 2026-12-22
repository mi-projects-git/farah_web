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
        private readonly IUniteWork _unitOfWork;
        private readonly IImageRepo _imageRepo;
        private readonly IMapper _mapper;

        public ProductService(IUniteWork unitOfWork, IImageRepo imageRepo, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _imageRepo = imageRepo;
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
                ImageUrl = product.ImageUrl,
                Quantity = product.Quantity,
                IsAvailable = product.IsAvailable,
                CategoryId = product.CategoryId
            };

            return Result<CreateProductResponseDto>.Success(response);
        }

        public async Task<Result<PagedBestSellerProductsResponseDto>> GetBestSellerProductsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            if (pageNumber < 1 || pageSize < 1 || (long)(pageNumber - 1) * pageSize > int.MaxValue)
            {
                return Result<PagedBestSellerProductsResponseDto>.Failure(
                    Error.Validation("ErrorType.Validation", "Page number and page size must be positive and within the supported range."));
            }

            var repository = _unitOfWork.GetRepository<Product>();
            var specification = new GetBestSellerSpacification(pageNumber, pageSize);
            var products = await repository.ListAsync(specification, cancellationToken);
            var totalCount = await repository.CountAsync(specification, cancellationToken);

            var items = products.Select(product => new BestSellerProductDto
                {
                    Id = product.Id,
                    NameOfProduct = product.NameOfProduct,
                    Description = product.Description,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    CountOfSell = product.CountOfSell,
                    Quantity = product.Quantity,
                    IsAvailable = product.IsAvailable,
                    CategoryId = product.CategoryId
                }).ToList();

            var response = new PagedBestSellerProductsResponseDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                ItemsCount = items.Count,
               
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items
            };

            return Result<PagedBestSellerProductsResponseDto>.Success(response);
        }

        public async Task<Result<IReadOnlyList<ProductWithReviewsDto>>> GetAllProductsWithReviewsAsync(
            CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.GetRepository<Product>()
                .ListAsync(new GetAllProductsSpecification(), cancellationToken);
            var response = _mapper.Map<List<ProductWithReviewsDto>>(products);

            return Result<IReadOnlyList<ProductWithReviewsDto>>.Success(response);
        }

        public async Task<Result<IReadOnlyList<ProductWithReviewsDto>>> SearchProductsAsync(
            string searchTerm,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Result<IReadOnlyList<ProductWithReviewsDto>>.Failure(
                    Error.Validation("Product.SearchTermRequired", "Search term cannot be empty."));
            }

            var products = await _unitOfWork.GetRepository<Product>()
                .ListAsync(new SearchProductsSpecification(searchTerm.Trim()), cancellationToken);
            var response = _mapper.Map<List<ProductWithReviewsDto>>(products);

            return Result<IReadOnlyList<ProductWithReviewsDto>>.Success(response);
        }
    }
}
