using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICompanion.App.Data.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.Property(t => t.Category)
            .HasConversion<int>(); // Category column is INT in database

        builder.Property(t => t.Location)
            .HasMaxLength(100);

        builder.Property(t => t.Priority)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(t => t.Notes)
            .HasMaxLength(2000);

        builder.Property(t => t.CancellationReason)
            .HasMaxLength(500);

        // Relationship: AssignedWorker
        builder.HasOne(t => t.AssignedWorker)
            .WithMany()
            .HasForeignKey(t => t.AssignedWorkerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relationship: Project
        builder.HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for common queries
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.Deadline);
        builder.HasIndex(t => t.Priority);
        builder.HasIndex(t => t.DeletedAt);
        builder.HasIndex(t => t.AssignedWorkerId);
        builder.HasIndex(t => t.ProjectId);

        // Composite indexes for task queue operations
        builder.HasIndex(t => new { t.AssignedWorkerId, t.QueuePosition })
            .HasDatabaseName("IX_Tasks_WorkerQueue")
            .HasFilter("[AssignedWorkerId] IS NOT NULL AND [DeletedAt] IS NULL");

        builder.HasIndex(t => new { t.AssignedWorkerId, t.Status })
            .HasDatabaseName("IX_Tasks_WorkerStatus")
            .IncludeProperties(t => new { t.ProjectId, t.Priority, t.AssignedAt })
            .HasFilter("[DeletedAt] IS NULL");
    }
}
