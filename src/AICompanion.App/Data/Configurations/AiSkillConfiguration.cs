using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the AiSkill entity.
/// </summary>
public class AiSkillConfiguration : IEntityTypeConfiguration<AiSkill>
{
    public void Configure(EntityTypeBuilder<AiSkill> builder)
    {
        builder.ToTable("AiSkills");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.SkillName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.ProficiencyLevel)
            .IsRequired();

        builder.Property(s => s.TasksCompleted)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(s => s.SuccessRate)
            .HasPrecision(5, 2)
            .HasDefaultValue(0.00m);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        // Relationship: Worker
        builder.HasOne(s => s.Worker)
            .WithMany()
            .HasForeignKey(s => s.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint: One worker can't have duplicate skills
        builder.HasIndex(s => new { s.WorkerId, s.SkillName })
            .IsUnique();

        // Indexes for performance
        builder.HasIndex(s => s.SkillName);
        builder.HasIndex(s => s.ProficiencyLevel);
    }
}
