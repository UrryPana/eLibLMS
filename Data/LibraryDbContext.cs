using Microsoft.EntityFrameworkCore;
using eLibrary.Models;

namespace eLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BorrowTransaction> BorrowTransactions => Set<BorrowTransaction>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.UserUuid).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.Role).IsRequired();
            entity.Property(e => e.Status).HasDefaultValue("Active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Books
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId);
            entity.HasIndex(e => e.Title).HasDatabaseName("idx_books_title");
            entity.HasIndex(e => e.ISBN).IsUnique().HasDatabaseName("idx_books_isbn");

            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Author).IsRequired();
            entity.Property(e => e.Category).IsRequired();
            entity.Property(e => e.TotalCopies).HasDefaultValue(1);
            entity.Property(e => e.AvailableCopies).HasDefaultValue(1);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // BorrowTransactions
        modelBuilder.Entity<BorrowTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.Property(e => e.Status).HasDefaultValue("Pending");
            entity.Property(e => e.FineAmount).HasDefaultValue(0.00m);
            entity.Property(e => e.FineWaived).HasDefaultValue(false);
            entity.Property(e => e.RequestDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Book)
                .WithMany(b => b.BorrowTransactions)
                .HasForeignKey(e => e.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany(u => u.BorrowTransactions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProcessedByLibrarian)
                .WithMany(u => u.ProcessedTransactions)
                .HasForeignKey(e => e.ProcessedByLibrarianId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SystemSettings
        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingKey);
        });

        // AuditLogs
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.ActorUser)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
