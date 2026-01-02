using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class CompanionStateConfiguration : IEntityTypeConfiguration<CompanionState>
{
    public void Configure(EntityTypeBuilder<CompanionState> builder)
    {
        builder.ToTable("companion_states");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Note: PostgreSQL uses jsonb for Metadata column
        // This is configured via convention in Npgsql provider

        builder.HasMany(c => c.Schedules)
            .WithOne(s => s.Companion)
            .HasForeignKey(s => s.CompanionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Companion)
            .HasForeignKey(m => m.CompanionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
