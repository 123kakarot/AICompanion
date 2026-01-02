using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for CodeExecution entity
/// </summary>
public class CodeExecutionConfiguration : IEntityTypeConfiguration<CodeExecution>
{
    public void Configure(EntityTypeBuilder<CodeExecution> builder)
    {
        builder.ToTable("CodeExecutions");

        builder.HasKey(ce => ce.Id);

        builder.Property(ce => ce.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ce => ce.BranchName)
            .HasMaxLength(200);

        builder.Property(ce => ce.PullRequestUrl)
            .HasMaxLength(500);

        builder.Property(ce => ce.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(ce => ce.Summary)
            .HasMaxLength(4000);

        builder.Property(ce => ce.CodeCoverage)
            .HasPrecision(5, 2);

        // Relationships
        builder.HasOne(ce => ce.Task)
            .WithMany()
            .HasForeignKey(ce => ce.TaskId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ce => ce.Worker)
            .WithMany()
            .HasForeignKey(ce => ce.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(ce => ce.GeneratedFiles)
            .WithOne(gf => gf.CodeExecution)
            .HasForeignKey(gf => gf.CodeExecutionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ce => ce.TestResults)
            .WithOne(tr => tr.CodeExecution)
            .HasForeignKey(tr => tr.CodeExecutionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(ce => ce.TaskId);
        builder.HasIndex(ce => ce.WorkerId);
        builder.HasIndex(ce => ce.Status);
        builder.HasIndex(ce => ce.StartedAt);
    }
}
