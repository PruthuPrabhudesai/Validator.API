
using DarbarAndCo.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineStore.API.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Properties
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.SKU)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.StockQuantity)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        // Unique SKU constraint
        builder.HasIndex(p => p.SKU)
            .IsUnique();

        // Ensure price cannot be negative
        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Products_Price",
                "[Price] >= 0"));

        // Ensure stock cannot be negative
        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Products_StockQuantity",
                "[StockQuantity] >= 0"));
    }
}
