using FarahProject.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Configutations
{
    public class ProductConfigration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.
                HasKey(p => p.Id);
            builder
                .Property(p => p.NameOfProduct)
                .IsRequired()
                .HasMaxLength(100);
            builder
                .Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(500);
            builder
                .Property(p => p.Color)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade); 
            builder.Property(p=>p.CreateAt).HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.IsAvailable).HasDefaultValue(true);

        }
    }
}
