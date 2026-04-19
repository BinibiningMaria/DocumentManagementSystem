using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagementSystem.Features.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasData(
                new Category { Id = 1, Name = "Policies" },
                new Category { Id = 2, Name = "Operations" },
                new Category { Id = 3, Name = "Finance" });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.Username).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Password).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@documentmanagement.local",
                    FirstName = "System",
                    LastName = "Admin",
                    Password = "admin123",
                    Role = UserRole.Admin
                },
                new User
                {
                    Id = 2,
                    Username = "staff",
                    Email = "staff@documentmanagement.local",
                    FirstName = "Default",
                    LastName = "Staff",
                    Password = "staff123",
                    Role = UserRole.Staff
                });
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.CreatedAt).IsRequired();

            entity.HasOne(x => x.Category)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AssignedUser)
                .WithMany(x => x.AssignedDocuments)
                .HasForeignKey(x => x.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasData(
                new Document
                {
                    Id = 1,
                    Title = "Employee Handbook",
                    Description = "Baseline onboarding and policy reference for staff members.",
                    CategoryId = 1,
                    AssignedUserId = 2,
                    CreatedAt = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc)
                },
                new Document
                {
                    Id = 2,
                    Title = "Archive Checklist",
                    Description = "Operational checklist for records retention and storage.",
                    CategoryId = 2,
                    AssignedUserId = 1,
                    CreatedAt = new DateTime(2026, 1, 12, 9, 30, 0, DateTimeKind.Utc)
                });
        });
    }
}
