using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for TestExecutionResult entity
/// </summary>
public class TestExecutionResultConfiguration : IEntityTypeConfiguration<TestExecutionResult>
{
    public void Configure(EntityTypeBuilder<TestExecutionResult> builder)
    {
        builder.ToTable("TestExecutionResults");

        builder.HasKey(tr => tr.Id);

        builder.Property(tr => tr.TestName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(tr => tr.TestType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(tr => tr.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(tr => tr.StackTrace)
            .HasMaxLength(4000);

        builder.Property(tr => tr.TestFilePath)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(tr => tr.CodeExecutionId);
        builder.HasIndex(tr => tr.TestType);
        builder.HasIndex(tr => tr.Passed);
        builder.HasIndex(tr => tr.RunAt);
    }
}
