using Bookstore2k9.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<UsedBook> UsedBooks => Set<UsedBook>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Slug).IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.OriginalPrice).HasColumnType("decimal(18,0)");
            entity.Property(b => b.SalePrice).HasColumnType("decimal(18,0)");

            entity.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasOne(d => d.Category)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.RecommendedBook)
                .WithMany(b => b.RecommendedDocuments)
                .HasForeignKey(d => d.RecommendedBookId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<UsedBook>(entity =>
        {
            entity.Property(u => u.OriginalPrice).HasColumnType("decimal(18,0)");
            entity.Property(u => u.SalePrice).HasColumnType("decimal(18,0)");

            entity.HasOne(u => u.Category)
                .WithMany(c => c.UsedBooks)
                .HasForeignKey(u => u.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
