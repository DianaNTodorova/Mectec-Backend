using Microsoft.EntityFrameworkCore;
using Mectec.Core.Entities;

namespace Mectec.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).ValueGeneratedOnAdd();
                entity.Property(p => p.Title).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Price).HasPrecision(10, 2);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.Property(p => p.Category).HasMaxLength(100);
                entity.Property(p => p.ArticleNumber).HasMaxLength(50);
                entity.Property(p => p.ImageUrl).HasMaxLength(500);
            });
        }
    }
}
