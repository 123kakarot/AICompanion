using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AICompanion.Tests.Data.Repositories;

public class CompanionStateRepositoryTests
{
    private static TestDbContext CreateTestContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new TestDbContext(options);
    }

    [Fact]
    public async Task AddCompanionState_ShouldAddAndReturnWithId()
    {
        // Arrange
        using var context = CreateTestContext();
        var state = new CompanionState
        {
            Name = "AICompanion",
            Status = CompanionStatus.Resting
        };

        // Act
        context.CompanionStates.Add(state);
        await context.SaveChangesAsync();

        // Assert
        state.Id.Should().BeGreaterThan(0);
        state.Name.Should().Be("AICompanion");
    }

    [Fact]
    public async Task GetCompanionState_ShouldReturnExisting()
    {
        // Arrange
        using var context = CreateTestContext();
        var existing = new CompanionState
        {
            Name = "ExistingCompanion",
            Status = CompanionStatus.Awake
        };
        context.CompanionStates.Add(existing);
        await context.SaveChangesAsync();

        // Act
        var result = await context.CompanionStates.FirstOrDefaultAsync();

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("ExistingCompanion");
    }

    [Fact]
    public async Task UpdateStatus_ShouldUpdateToAwake_WithLastWakeTime()
    {
        // Arrange
        using var context = CreateTestContext();
        var state = new CompanionState { Name = "Test", Status = CompanionStatus.Resting };
        context.CompanionStates.Add(state);
        await context.SaveChangesAsync();

        var beforeUpdate = DateTime.UtcNow;

        // Act
        state.Status = CompanionStatus.Awake;
        state.LastWakeTime = DateTime.UtcNow;
        await context.SaveChangesAsync();

        // Assert
        var result = await context.CompanionStates.FindAsync(state.Id);
        result!.Status.Should().Be(CompanionStatus.Awake);
        result.LastWakeTime.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public async Task UpdateStatus_ShouldUpdateToResting_WithLastRestTime()
    {
        // Arrange
        using var context = CreateTestContext();
        var state = new CompanionState { Name = "Test", Status = CompanionStatus.Awake };
        context.CompanionStates.Add(state);
        await context.SaveChangesAsync();

        var beforeUpdate = DateTime.UtcNow;

        // Act
        state.Status = CompanionStatus.Resting;
        state.LastRestTime = DateTime.UtcNow;
        await context.SaveChangesAsync();

        // Assert
        var result = await context.CompanionStates.FindAsync(state.Id);
        result!.Status.Should().Be(CompanionStatus.Resting);
        result.LastRestTime.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public async Task GetSchedules_ShouldReturnActiveSchedules()
    {
        // Arrange
        using var context = CreateTestContext();
        var companion = new CompanionState { Name = "Test", Status = CompanionStatus.Awake };
        context.CompanionStates.Add(companion);
        await context.SaveChangesAsync();

        context.Schedules.Add(new Schedule
        {
            CompanionId = companion.Id,
            Description = "Active Schedule",
            IsActive = true,
            Type = ScheduleType.WakeUp
        });
        context.Schedules.Add(new Schedule
        {
            CompanionId = companion.Id,
            Description = "Inactive Schedule",
            IsActive = false,
            Type = ScheduleType.Rest
        });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Schedules
            .Where(s => s.CompanionId == companion.Id && s.IsActive)
            .ToListAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Description.Should().Be("Active Schedule");
    }

    [Fact]
    public async Task GetCompanionWithSchedules_ShouldIncludeSchedules()
    {
        // Arrange
        using var context = CreateTestContext();
        var companion = new CompanionState { Name = "Test", Status = CompanionStatus.Awake };
        context.CompanionStates.Add(companion);
        await context.SaveChangesAsync();

        context.Schedules.Add(new Schedule
        {
            CompanionId = companion.Id,
            Description = "Schedule 1",
            IsActive = true,
            Type = ScheduleType.WakeUp
        });
        context.Schedules.Add(new Schedule
        {
            CompanionId = companion.Id,
            Description = "Schedule 2",
            IsActive = false,
            Type = ScheduleType.Rest
        });
        await context.SaveChangesAsync();

        // Act - Include all schedules, then filter in memory
        // Note: Filtered Include works with real SQL providers, not InMemory
        var result = await context.CompanionStates
            .Include(c => c.Schedules)
            .FirstOrDefaultAsync();

        // Assert
        result.Should().NotBeNull();
        result!.Schedules.Should().HaveCount(2);

        // Filter active schedules in memory (as would be done in production code)
        var activeSchedules = result.Schedules.Where(s => s.IsActive).ToList();
        activeSchedules.Should().HaveCount(1);
        activeSchedules.First().Description.Should().Be("Schedule 1");
    }

    [Fact]
    public void CompanionState_DefaultStatus_ShouldBeResting()
    {
        // Arrange & Act
        var state = new CompanionState();

        // Assert
        state.Status.Should().Be(CompanionStatus.Resting);
    }
}
