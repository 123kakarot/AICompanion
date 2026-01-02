using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the AiWorker entity.
/// </summary>
public class AiWorkerConfiguration : IEntityTypeConfiguration<AiWorker>
{
    public void Configure(EntityTypeBuilder<AiWorker> builder)
    {
        builder.ToTable("AiWorkers");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.WorkerId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(a => a.WorkerId)
            .IsUnique();

        builder.Property(a => a.ModelName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.AvatarPath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(a => a.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.EnergyLevel)
            .IsRequired();

        builder.Property(a => a.TeamName)
            .HasMaxLength(100);

        // Ignore the computed Team property (it's an alias for TeamName)
        builder.Ignore(a => a.Team);

        builder.Property(a => a.IsLeader)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Soft delete configuration
        builder.HasQueryFilter(a => a.DeletedAt == null);

        // Navigation properties
        builder.HasOne(a => a.AssignedTask)
            .WithMany()
            .HasForeignKey(a => a.AssignedTaskId)
            .OnDelete(DeleteBehavior.SetNull);

        // Team hierarchy - self-referencing relationship
        builder.HasOne(a => a.Leader)
            .WithMany(a => a.TeamMembers)
            .HasForeignKey(a => a.LeaderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
