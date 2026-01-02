using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the TaskRequirement entity.
/// </summary>
public class TaskRequirementConfiguration : IEntityTypeConfiguration<TaskRequirement>
{
    public void Configure(EntityTypeBuilder<TaskRequirement> builder)
    {
        builder.ToTable("TaskRequirements");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.RequiredSkill)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.MinimumProficiency)
            .IsRequired();

        builder.Property(r => r.Weight)
            .IsRequired()
            .HasDefaultValue(5);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        // Relationship: Task
        builder.HasOne(r => r.Task)
            .WithMany()
            .HasForeignKey(r => r.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.HasIndex(r => r.TaskId);
        builder.HasIndex(r => r.RequiredSkill);
    }
}
