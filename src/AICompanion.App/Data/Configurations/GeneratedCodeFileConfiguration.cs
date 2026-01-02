using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for GeneratedCodeFile entity
/// </summary>
public class GeneratedCodeFileConfiguration : IEntityTypeConfiguration<GeneratedCodeFile>
{
    public void Configure(EntityTypeBuilder<GeneratedCodeFile> builder)
    {
        builder.ToTable("GeneratedCodeFiles");

        builder.HasKey(gf => gf.Id);

        builder.Property(gf => gf.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(gf => gf.FileType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(gf => gf.Content)
            .IsRequired();

        builder.Property(gf => gf.Language)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(gf => gf.DiskPath)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(gf => gf.CodeExecutionId);
        builder.HasIndex(gf => gf.FileType);
        builder.HasIndex(gf => gf.GeneratedAt);
    }
}
