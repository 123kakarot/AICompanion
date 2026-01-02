using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

/// <summary>
/// Entity Framework configuration for the AiCommunication entity.
/// </summary>
public class AiCommunicationConfiguration : IEntityTypeConfiguration<AiCommunication>
{
    public void Configure(EntityTypeBuilder<AiCommunication> builder)
    {
        builder.ToTable("AiCommunications");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.MessageType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Content)
            .IsRequired();

        builder.Property(c => c.IsRead)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CapabilityScore)
            .HasDefaultValue(null);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // Relationship: FromWorker
        builder.HasOne(c => c.FromWorker)
            .WithMany()
            .HasForeignKey(c => c.FromWorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: ToWorker (nullable for broadcast)
        builder.HasOne(c => c.ToWorker)
            .WithMany()
            .HasForeignKey(c => c.ToWorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Task (nullable)
        builder.HasOne(c => c.Task)
            .WithMany()
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for performance
        builder.HasIndex(c => c.FromWorkerId);
        builder.HasIndex(c => c.ToWorkerId);
        builder.HasIndex(c => c.TaskId);
        builder.HasIndex(c => c.MessageType);
        builder.HasIndex(c => c.CreatedAt);
    }
}
