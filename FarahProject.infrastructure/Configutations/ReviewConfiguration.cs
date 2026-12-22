using FarahProject.infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarahProject.infrastructure.Configutations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);
            builder.HasOne(r => r.user)
                .WithMany()
                .HasForeignKey(r => r.userID)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(r => r.product)
            .WithMany(product => product.Reviews)
            .HasForeignKey(r => r.productID)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
