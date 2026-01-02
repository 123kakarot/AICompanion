using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.App.Data;

/// <summary>
/// Entity Framework Core DbContext for AICompanion.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CompanionState> CompanionStates { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<ZaloToken> ZaloTokens { get; set; }
    public DbSet<QaResponse> QaResponses { get; set; }
    public DbSet<AiWorker> AiWorkers { get; set; }
    public DbSet<AiCommunication> AiCommunications { get; set; }
    public DbSet<AiSkill> AiSkills { get; set; }
    public DbSet<TaskRequirement> TaskRequirements { get; set; }
    public DbSet<ConversationThread> ConversationThreads { get; set; }
    public DbSet<ConversationMessage> ConversationMessages { get; set; }
    public DbSet<CodeExecution> CodeExecutions { get; set; }
    public DbSet<GeneratedCodeFile> GeneratedCodeFiles { get; set; }
    public DbSet<TestExecutionResult> TestExecutionResults { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskExecution> TaskExecutions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global query filter for soft delete
        modelBuilder.Entity<TaskItem>()
            .HasQueryFilter(t => t.DeletedAt == null);
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
