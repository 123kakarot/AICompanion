-- =============================================
-- Create AiWorkers Table and Seed Data
-- Database: aicompanion
-- =============================================

USE aicompanion;
GO

-- Create AiWorkers table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AiWorkers] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [WorkerId] NVARCHAR(50) NOT NULL,
        [ModelName] NVARCHAR(100) NOT NULL,
        [AvatarPath] NVARCHAR(500) NOT NULL,
        [EnergyLevel] INT NOT NULL,
        [Status] NVARCHAR(50) NOT NULL,
        [RestUntil] DATETIME2(7) NULL,
        [AssignedTaskId] INT NULL,
        [TasksCompleted] INT NOT NULL DEFAULT 0,
        [TasksAssigned] INT NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME2(7) NOT NULL,
        [UpdatedAt] DATETIME2(7) NOT NULL,
        [DeletedAt] DATETIME2(7) NULL,
        CONSTRAINT [PK_AiWorkers] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [IX_AiWorkers_WorkerId] UNIQUE NONCLUSTERED ([WorkerId] ASC)
    );

    -- Add foreign key to Tasks table if it exists
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') AND type in (N'U'))
    BEGIN
        ALTER TABLE [dbo].[AiWorkers]
        ADD CONSTRAINT [FK_AiWorkers_Tasks_AssignedTaskId]
        FOREIGN KEY([AssignedTaskId]) REFERENCES [dbo].[Tasks] ([Id])
        ON DELETE SET NULL;
    END

    PRINT 'AiWorkers table created successfully.';
END
ELSE
BEGIN
    PRINT 'AiWorkers table already exists.';
END
GO

-- Insert seed data (12 AI workers) if table is empty
IF NOT EXISTS (SELECT 1 FROM [dbo].[AiWorkers])
BEGIN
    DECLARE @Now DATETIME2(7) = GETUTCDATE();

    INSERT INTO [dbo].[AiWorkers]
        ([WorkerId], [ModelName], [AvatarPath], [EnergyLevel], [Status], [RestUntil], [AssignedTaskId], [TasksCompleted], [TasksAssigned], [CreatedAt], [UpdatedAt], [DeletedAt])
    VALUES
        -- Sonnet Models (4 workers)
        ('AI_001', 'Claude Sonnet 4', '/Assets/Avatars/sonnet-1.png', 100, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_002', 'Claude Sonnet 4', '/Assets/Avatars/sonnet-2.png', 100, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_003', 'Claude Sonnet 3.5', '/Assets/Avatars/sonnet-3.png', 90, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_004', 'Claude Sonnet 3.5', '/Assets/Avatars/sonnet-4.png', 85, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),

        -- Opus Models (4 workers)
        ('AI_005', 'Claude Opus 4', '/Assets/Avatars/opus-1.png', 100, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_006', 'Claude Opus 4', '/Assets/Avatars/opus-2.png', 95, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_007', 'Claude Opus 3', '/Assets/Avatars/opus-3.png', 80, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_008', 'Claude Opus 3', '/Assets/Avatars/opus-4.png', 75, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),

        -- Haiku Models (4 workers)
        ('AI_009', 'Claude Haiku 3.5', '/Assets/Avatars/haiku-1.png', 100, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_010', 'Claude Haiku 3.5', '/Assets/Avatars/haiku-2.png', 90, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_011', 'Claude Haiku 3', '/Assets/Avatars/haiku-3.png', 85, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL),
        ('AI_012', 'Claude Haiku 3', '/Assets/Avatars/haiku-4.png', 80, 'Available', NULL, NULL, 0, 0, @Now, @Now, NULL);

    PRINT 'Successfully inserted 12 AI workers.';
END
ELSE
BEGIN
    PRINT 'AI workers already exist. Skipping seed data.';
END
GO

-- Verify the data
SELECT
    Id,
    WorkerId,
    ModelName,
    EnergyLevel,
    Status,
    TasksCompleted,
    TasksAssigned,
    CreatedAt
FROM [dbo].[AiWorkers]
ORDER BY WorkerId;
GO

PRINT 'Script completed successfully!';
GO
