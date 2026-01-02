using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class ConversationThreadConfiguration : IEntityTypeConfiguration<ConversationThread>
{
    public void Configure(EntityTypeBuilder<ConversationThread> builder)
    {
        builder.ToTable("ConversationThreads");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Topic)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Type)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.TeamName)
            .HasMaxLength(100);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Relationships
        builder.HasOne(c => c.Initiator)
            .WithMany()
            .HasForeignKey(c => c.InitiatorWorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Task)
            .WithMany()
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Thread)
            .HasForeignKey(m => m.ConversationThreadId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(c => c.InitiatorWorkerId);
        builder.HasIndex(c => c.TaskId);
        builder.HasIndex(c => c.TeamName);
        builder.HasIndex(c => c.IsActive);
        builder.HasIndex(c => c.CreatedAt);
    }
}
