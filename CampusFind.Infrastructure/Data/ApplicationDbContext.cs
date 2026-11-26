using CampusFind.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Data;

/// <summary>Entity Framework Core database context for CampusFind, including Identity tables.</summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ItemCategory> Categories => Set<ItemCategory>();

    public DbSet<LostFoundItem> Items => Set<LostFoundItem>();

    public DbSet<OwnershipClaim> Claims => Set<OwnershipClaim>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.StudentNumber).HasMaxLength(20).IsRequired();
            entity.HasIndex(u => u.StudentNumber).IsUnique();
        });

        builder.Entity<ItemCategory>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(50).IsRequired();
            entity.Property(c => c.Description).HasMaxLength(200);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<LostFoundItem>(entity =>
        {
            entity.Property(i => i.Title).HasMaxLength(120).IsRequired();
            entity.Property(i => i.Description).HasMaxLength(2000).IsRequired();
            entity.Property(i => i.Location).HasMaxLength(120).IsRequired();
            entity.Property(i => i.ImagePath).HasMaxLength(300);
            entity.Property(i => i.Type).HasConversion<string>().HasMaxLength(16);
            entity.Property(i => i.Status).HasConversion<string>().HasMaxLength(16);

            entity.HasIndex(i => i.Status);
            entity.HasIndex(i => i.CreatedAt);
            entity.HasIndex(i => i.UserId);
            entity.HasIndex(i => i.CategoryId);

            entity.HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<OwnershipClaim>(entity =>
        {
            entity.Property(c => c.ProofDescription).HasMaxLength(2000).IsRequired();
            entity.Property(c => c.AdminNote).HasMaxLength(1000);
            entity.Property(c => c.Status).HasConversion<string>().HasMaxLength(16);

            entity.HasIndex(c => c.ItemId);
            entity.HasIndex(c => c.UserId);
            entity.HasIndex(c => c.Status);

            entity.HasOne(c => c.Item)
                .WithMany(i => i.Claims)
                .HasForeignKey(c => c.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.Property(n => n.Title).HasMaxLength(100).IsRequired();
            entity.Property(n => n.Message).HasMaxLength(500).IsRequired();

            entity.HasIndex(n => new { n.UserId, n.IsRead });

            // RelatedItemId / RelatedClaimId are intentionally stored without foreign keys:
            // notifications are historical messages that must remain readable even after
            // the referenced item or claim is deleted.
            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
