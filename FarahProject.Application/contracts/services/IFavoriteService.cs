using FarahProject.Application.Dtos;
using StockManagment.Application.common;

namespace FarahProject.Application.contracts.services
{
    public interface IFavoriteService
    {
        Task<Result<IReadOnlyList<FavoriteResponseDto>>> GetFavoritesAsync(
            string userId,
            CancellationToken cancellationToken);
        Task<Result<FavoriteResponseDto>> AddFavoriteAsync(
            string userId,
            FavoriteRequestDto request,
            CancellationToken cancellationToken);
        Task<Result<FavoriteResponseDto>> UpdateFavoriteAsync(
            string userId,
            Guid favoriteId,
            FavoriteRequestDto request,
            CancellationToken cancellationToken);
        Task<Result<bool>> DeleteFavoriteAsync(
            string userId,
            Guid favoriteId,
            CancellationToken cancellationToken);
    }
}
