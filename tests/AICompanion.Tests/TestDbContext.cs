using AICompanion.App.Data;
using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.Tests;

/// <summary>
/// Test-specific DbContext that works with InMemory provider.
/// Avoids PostgreSQL-specific configurations that don't work with InMemory.
/// </summary>
public class TestDbContext : DbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
    {
    }

    public DbSet<CompanionState> CompanionStates { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<ZaloToken> ZaloTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure TaskItem soft delete filter
        modelBuilder.Entity<TaskItem>()
            .HasQueryFilter(t => t.DeletedAt == null);

        // Configure relationships without PostgreSQL-specific types
        modelBuilder.Entity<CompanionState>(builder =>
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Status).HasConversion<string>();
            builder.HasMany(c => c.Schedules).WithOne(s => s.Companion).HasForeignKey(s => s.CompanionId);
            builder.HasMany(c => c.Messages).WithOne(m => m.Companion).HasForeignKey(m => m.CompanionId);
            // Skip Metadata - JsonDocument isn't supported in InMemory
            builder.Ignore(c => c.Metadata);
        });

        modelBuilder.Entity<Schedule>(builder =>
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.CronExpression).HasMaxLength(100);
            builder.Property(s => s.Type).HasConversion<string>();
        });

        modelBuilder.Entity<TaskItem>(builder =>
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Title).HasMaxLength(200).IsRequired();
            builder.Property(t => t.Status).HasConversion<string>();
            builder.Property(t => t.Priority).HasConversion<string>();
            builder.Property(t => t.Category).HasConversion<string>();
        });

        modelBuilder.Entity<Message>(builder =>
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.ZaloUserId).HasMaxLength(100).IsRequired();
            builder.Property(m => m.Direction).HasConversion<string>();
            builder.Property(m => m.Content).HasMaxLength(5000).IsRequired();
            // Skip Metadata - JsonDocument isn't supported in InMemory
            builder.Ignore(m => m.Metadata);
        });

        modelBuilder.Entity<ZaloToken>(builder =>
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.AccessToken).HasMaxLength(500).IsRequired();
            builder.Property(t => t.RefreshToken).HasMaxLength(500).IsRequired();
        });
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
