using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the Project entity.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.RepositoryUrl)
            .HasMaxLength(500);

        builder.Property(p => p.LocalCodePath)
            .HasMaxLength(500);

        builder.Property(p => p.TeamName)
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasConversion<int>()
            .IsRequired();

        // Soft delete query filter
        builder.HasQueryFilter(p => p.DeletedAt == null);

        // One-to-many: Project has many Tasks
        builder.HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.TeamName);
        builder.HasIndex(p => p.Priority);
        builder.HasIndex(p => p.DeletedAt);
    }
}
