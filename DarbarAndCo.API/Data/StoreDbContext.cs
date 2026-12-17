using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DarbarAndCo.Application.Models;

namespace DarbarAndCo.Infrastructure.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        // Product Catalog tables
        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly); // Applies, all the configurations from the same assembly as StoreDbContext. Remember, any class implementing IEntityTypeConfiguration<TEntity> becomes a configuration class.
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder) // Here we're creating a separate configuration class.
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<ProductCategory>()
        //        .HasKey(pc => new { pc.ProductId, pc.CategoryId }); // We had to do this when configurations folder containing classes implementing IEntityTypeConfiguration<TEntity> was removed. Now, we can remove this code and use the configuration class instead.
        //}
    }
}
