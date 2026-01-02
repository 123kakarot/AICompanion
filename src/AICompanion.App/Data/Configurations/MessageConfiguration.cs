using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.ZaloUserId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.Direction)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(m => m.Content)
            .HasMaxLength(5000)
            .IsRequired();

        // Note: PostgreSQL uses jsonb for Metadata column
        // This is configured via convention in Npgsql provider

        // Indexes for common queries
        builder.HasIndex(m => m.ZaloUserId);
        builder.HasIndex(m => m.SentAt);
        builder.HasIndex(m => m.IsRead);
    }
}
