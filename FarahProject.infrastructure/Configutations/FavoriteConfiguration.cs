using FarahProject.infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarahProject.infrastructure.Configutations
{
    public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.HasKey(favorite => favorite.Id);

            builder.HasOne(favorite => favorite.User)
                .WithMany()
                .HasForeignKey(favorite => favorite.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(favorite => favorite.Product)
                .WithMany()
                .HasForeignKey(favorite => favorite.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(favorite => new { favorite.UserId, favorite.ProductId })
                .IsUnique();
        }
    }
}
