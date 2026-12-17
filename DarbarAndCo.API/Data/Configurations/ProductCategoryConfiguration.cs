
using DarbarAndCo.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DarbarAndCo.Infrastructure.Data.Configurations;

public class ProductCategoryConfiguration
    : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        // Composite Primary Key
        builder.HasKey(pc => new
        {
            pc.ProductId,
            pc.CategoryId
        });

        // Product Relationship
        builder.HasOne(pc => pc.Product)
            .WithMany(p => p.ProductCategories)
            .HasForeignKey(pc => pc.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Category Relationship
        builder.HasOne(pc => pc.Category)
            .WithMany(c => c.ProductCategories)
            .HasForeignKey(pc => pc.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for category-based product lookups
        builder.HasIndex(pc => pc.CategoryId);
    }
}
