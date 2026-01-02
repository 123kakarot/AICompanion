using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class QaResponseConfiguration : IEntityTypeConfiguration<QaResponse>
{
    public void Configure(EntityTypeBuilder<QaResponse> builder)
    {
        builder.ToTable("qa_responses");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Keywords)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(q => q.QuestionExample)
            .HasMaxLength(500);

        builder.Property(q => q.Response)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(q => q.Category)
            .HasMaxLength(50);

        builder.Property(q => q.Priority)
            .HasDefaultValue(0);

        builder.Property(q => q.IsActive)
            .HasDefaultValue(true);

        // Indexes
        builder.HasIndex(q => q.IsActive);
        builder.HasIndex(q => q.Category);
        builder.HasIndex(q => q.Priority);
    }
}
