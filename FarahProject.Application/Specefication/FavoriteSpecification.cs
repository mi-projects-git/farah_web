using FarahProject.Domain.contract;
using FarahProject.infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarahProject.Application.Specefication
{
    public class FavoriteSpecification : BaseSpecification<Favorite>
    {
        public FavoriteSpecification(
            string userId,
            Guid? favoriteId = null,
            Guid? productId = null,
            Guid? excludedFavoriteId = null)
            : base(favorite => favorite.UserId == userId
                && (!favoriteId.HasValue || favorite.Id == favoriteId.Value)
                && (!productId.HasValue || favorite.ProductId == productId.Value)
                && (!excludedFavoriteId.HasValue || favorite.Id != excludedFavoriteId.Value))
        {
            AddIncludeChain(query => query.Include(favorite => favorite.Product));
        }
    }
}
