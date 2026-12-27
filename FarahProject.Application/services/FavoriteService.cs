using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using FarahProject.Application.Specefication;
using FarahProject.Domain.contract;
using FarahProject.Domain.Entity;
using FarahProject.infrastructure.Data.Entities;
using StockManagment.Application.common;

namespace FarahProject.Application.services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IUniteWork _unitOfWork;

        public FavoriteService(IUniteWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<IReadOnlyList<FavoriteResponseDto>>> GetFavoritesAsync(
            string userId,
            CancellationToken cancellationToken)
        {
            var favorites = await _unitOfWork.GetRepository<Favorite>()
                .ListAsync(new FavoriteSpecification(userId), cancellationToken);
            var response = favorites
                .Select(favorite => MapFavorite(favorite, favorite.Product))
                .ToList();
            return Result<IReadOnlyList<FavoriteResponseDto>>.Success(response);
        }

        public async Task<Result<FavoriteResponseDto>> AddFavoriteAsync(
            string userId,
            FavoriteRequestDto request,
            CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.GetRepository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);
            if (product is null)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Product not found."));
            }

            var favoriteRepository = _unitOfWork.GetRepository<Favorite>();
            var existingFavorites = await favoriteRepository.ListAsync(
                new FavoriteSpecification(userId, productId: request.ProductId),
                cancellationToken);
            if (existingFavorites.Count > 0)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.Conflict("Favorite.AlreadyExists", "This product is already in your favorites."));
            }

            var favorite = new Favorite
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProductId = product.Id
            };
            favoriteRepository.InsertData(favorite, cancellationToken);

            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (saveResult == 0)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.Failure("Favorite.AddFailed", "Failed to add the product to favorites."));
            }

            return Result<FavoriteResponseDto>.Success(MapFavorite(favorite, product));
        }

        public async Task<Result<FavoriteResponseDto>> UpdateFavoriteAsync(
            string userId,
            Guid favoriteId,
            FavoriteRequestDto request,
            CancellationToken cancellationToken)
        {
            var favoriteRepository = _unitOfWork.GetRepository<Favorite>();
            var favorites = await favoriteRepository.ListAsync(
                new FavoriteSpecification(userId, favoriteId: favoriteId),
                cancellationToken);
            var favorite = favorites.FirstOrDefault();
            if (favorite is null)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Favorite not found."));
            }

            var product = await _unitOfWork.GetRepository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);
            if (product is null)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Product not found."));
            }

            var duplicateFavorites = await favoriteRepository.ListAsync(
                new FavoriteSpecification(
                    userId,
                    productId: request.ProductId,
                    excludedFavoriteId: favoriteId),
                cancellationToken);
            if (duplicateFavorites.Count > 0)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.Conflict("Favorite.AlreadyExists", "This product is already in your favorites."));
            }

            favorite.ProductId = product.Id;
            favoriteRepository.UpdateData(new Favorite
            {
                Id = favorite.Id,
                UserId = favorite.UserId,
                ProductId = favorite.ProductId
            }, cancellationToken);

            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (saveResult == 0)
            {
                return Result<FavoriteResponseDto>.Failure(
                    Error.Failure("Favorite.UpdateFailed", "Failed to update the favorite."));
            }

            return Result<FavoriteResponseDto>.Success(MapFavorite(favorite, product));
        }

        public async Task<Result<bool>> DeleteFavoriteAsync(
            string userId,
            Guid favoriteId,
            CancellationToken cancellationToken)
        {
            var favoriteRepository = _unitOfWork.GetRepository<Favorite>();
            var favorites = await favoriteRepository.ListAsync(
                new FavoriteSpecification(userId, favoriteId: favoriteId),
                cancellationToken);
            var favorite = favorites.FirstOrDefault();
            if (favorite is null)
            {
                return Result<bool>.Failure(
                    Error.NotFound("ErrorType.NotFound", "Favorite not found."));
            }

            favoriteRepository.DeleteData(favorite, cancellationToken);
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);
            if (saveResult == 0)
            {
                return Result<bool>.Failure(
                    Error.Failure("Favorite.DeleteFailed", "Failed to delete the favorite."));
            }

            return Result<bool>.Success(true);
        }

        private static FavoriteResponseDto MapFavorite(Favorite favorite, Product product)
        {
            return new FavoriteResponseDto
            {
                Id = favorite.Id,
                ProductId = favorite.ProductId,
                NameOfProduct = product.NameOfProduct,
                Description = product.Description,
                Price = product.Price,
                Color = product.Color,
                Rating = product.Rating,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            };
        }
    }
}
