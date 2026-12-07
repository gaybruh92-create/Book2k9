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
    public DbSet<BookPreviewPage> BookPreviewPages => Set<BookPreviewPage>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<UsedBook> UsedBooks => Set<UsedBook>();
    public DbSet<UsedBookReservation> UsedBookReservations => Set<UsedBookReservation>();
    public DbSet<StudentUser> StudentUsers => Set<StudentUser>();
    public DbSet<SavedBook> SavedBooks => Set<SavedBook>();
    public DbSet<SavedUsedBook> SavedUsedBooks => Set<SavedUsedBook>();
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

            entity.HasOne(u => u.RelatedBook)
                .WithMany()
                .HasForeignKey(u => u.RelatedBookId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<BookPreviewPage>(entity =>
        {
            entity.HasOne(p => p.Book)
                .WithMany(b => b.PreviewPages)
                .HasForeignKey(p => p.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentUser>(entity =>
        {
            entity.HasIndex(s => s.Email).IsUnique();
        });

        modelBuilder.Entity<SavedBook>(entity =>
        {
            entity.HasIndex(sb => new { sb.StudentUserId, sb.BookId }).IsUnique();

            entity.HasOne(sb => sb.StudentUser)
                .WithMany(s => s.SavedBooks)
                .HasForeignKey(sb => sb.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sb => sb.Book)
                .WithMany()
                .HasForeignKey(sb => sb.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SavedUsedBook>(entity =>
        {
            entity.HasIndex(su => new { su.StudentUserId, su.UsedBookId }).IsUnique();

            entity.HasOne(su => su.StudentUser)
                .WithMany(s => s.SavedUsedBooks)
                .HasForeignKey(su => su.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(su => su.UsedBook)
                .WithMany()
                .HasForeignKey(su => su.UsedBookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UsedBookReservation>(entity =>
        {
            entity.HasIndex(r => new { r.UsedBookId, r.Status });
            entity.HasIndex(r => new { r.Status, r.ExpiresAt });
            entity.HasIndex(r => new { r.StudentUserId, r.ReservedAt });

            entity.HasOne(r => r.UsedBook)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UsedBookId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.StudentUser)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.StudentUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
