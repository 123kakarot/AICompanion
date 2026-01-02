using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Data;

/// <summary>
/// Seeds AI Worker data into the database on startup.
/// </summary>
public static class AiWorkerDataSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger? logger = null)
    {
        // Check if already seeded
        if (await context.AiWorkers.AnyAsync())
        {
            logger?.LogDebug("AI Worker data already seeded, skipping.");
            return;
        }

        logger?.LogInformation("Seeding AI Worker data...");

        var workers = GetSeedData();
        await context.AiWorkers.AddRangeAsync(workers);
        await context.SaveChangesAsync();

        logger?.LogInformation("Seeded {Count} AI Workers", workers.Count);
    }

    private static List<AiWorker> GetSeedData()
    {
        var now = DateTime.UtcNow;

        return new List<AiWorker>
        {
            // === LEADERSHIP TEAM ===
            new AiWorker
            {
                WorkerId = "AI_001",
                Name = "Atlas (Team Leader)",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Available",
                Skills = "Leadership, Architecture, Code Review, Planning",
                TeamName = "Development",
                IsLeader = true,
                TasksCompleted = 15,
                TasksAssigned = 18,
                CreatedAt = now
            },

            // === BACKEND TEAM (Development) ===
            new AiWorker
            {
                WorkerId = "AI_002",
                Name = "Nova",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 90,
                Status = "Available",
                Skills = "C#, .NET Core, API Design, SQL Server",
                TeamName = "Development",
                IsLeader = false,
                TasksCompleted = 12,
                TasksAssigned = 15,
                CreatedAt = now
            },
            new AiWorker
            {
                WorkerId = "AI_003",
                Name = "Spark",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 85,
                Status = "Available",
                Skills = "Database Design, EF Core, Performance Optimization",
                TeamName = "Development",
                IsLeader = false,
                TasksCompleted = 10,
                TasksAssigned = 12,
                CreatedAt = now
            },

            // === FRONTEND TEAM (UI/UX) ===
            new AiWorker
            {
                WorkerId = "AI_004",
                Name = "Pixel",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 95,
                Status = "Available",
                Skills = "WPF, XAML, UI/UX Design, MVVM",
                TeamName = "UI/UX",
                IsLeader = false,
                TasksCompleted = 8,
                TasksAssigned = 10,
                CreatedAt = now
            },
            new AiWorker
            {
                WorkerId = "AI_005",
                Name = "Canvas",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 80,
                Status = "Available",
                Skills = "Animations, Styling, Responsive Design",
                TeamName = "UI/UX",
                IsLeader = false,
                TasksCompleted = 7,
                TasksAssigned = 9,
                CreatedAt = now
            },

            // === TESTING TEAM (QA) ===
            new AiWorker
            {
                WorkerId = "AI_006",
                Name = "Validator",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Available",
                Skills = "Unit Testing, Integration Testing, xUnit",
                TeamName = "QA",
                IsLeader = false,
                TasksCompleted = 14,
                TasksAssigned = 16,
                CreatedAt = now
            },
            new AiWorker
            {
                WorkerId = "AI_007",
                Name = "Inspector",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 90,
                Status = "Available",
                Skills = "Code Quality, Security Testing, Performance Testing",
                TeamName = "QA",
                IsLeader = false,
                TasksCompleted = 11,
                TasksAssigned = 13,
                CreatedAt = now
            },

            // === DEVOPS TEAM ===
            new AiWorker
            {
                WorkerId = "AI_008",
                Name = "Deploy",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 85,
                Status = "Available",
                Skills = "CI/CD, Docker, Git, Azure DevOps",
                TeamName = "DevOps",
                IsLeader = false,
                TasksCompleted = 9,
                TasksAssigned = 11,
                CreatedAt = now
            },

            // === DOCUMENTATION TEAM ===
            new AiWorker
            {
                WorkerId = "AI_009",
                Name = "Scribe",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 95,
                Status = "Available",
                Skills = "Technical Writing, API Documentation, User Guides",
                TeamName = "Documentation",
                IsLeader = false,
                TasksCompleted = 6,
                TasksAssigned = 8,
                CreatedAt = now
            },

            // === VERSATILE WORKERS (Multi-skilled) ===
            new AiWorker
            {
                WorkerId = "AI_010",
                Name = "Flex",
                ModelName = "Claude Sonnet 4.5",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Available",
                Skills = "Full Stack, Debugging, Refactoring, Support",
                TeamName = "Development",
                IsLeader = false,
                TasksCompleted = 13,
                TasksAssigned = 15,
                CreatedAt = now
            },
            new AiWorker
            {
                WorkerId = "AI_011",
                Name = "Swift",
                ModelName = "Claude Haiku",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Available",
                Skills = "Quick Tasks, Bug Fixes, Code Generation",
                TeamName = "Development",
                IsLeader = false,
                TasksCompleted = 20,
                TasksAssigned = 22,
                CreatedAt = now
            },
            new AiWorker
            {
                WorkerId = "AI_012",
                Name = "Titan",
                ModelName = "Claude Opus 4",
                AvatarPath = "/Resources/robot-avatar.png",
                EnergyLevel = 100,
                Status = "Resting",
                Skills = "Complex Problems, Architecture, Innovation",
                TeamName = "Development",
                IsLeader = false,
                TasksCompleted = 5,
                TasksAssigned = 7,
                RestUntil = now.AddHours(1),
                CreatedAt = now
            }
        };
    }
}
