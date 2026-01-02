-- =============================================
-- Add Team Structure to AiWorkers Table
-- Database: aicompanion
-- Phase 2: Teams & Leadership
-- =============================================

USE aicompanion;
GO

PRINT 'Starting Team Structure Migration...';
GO

-- Add TeamName column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND name = 'TeamName')
BEGIN
    ALTER TABLE [dbo].[AiWorkers]
    ADD [TeamName] NVARCHAR(100) NULL;
    PRINT 'Added TeamName column.';
END
ELSE
BEGIN
    PRINT 'TeamName column already exists.';
END
GO

-- Add IsLeader column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND name = 'IsLeader')
BEGIN
    ALTER TABLE [dbo].[AiWorkers]
    ADD [IsLeader] BIT NOT NULL DEFAULT 0;
    PRINT 'Added IsLeader column.';
END
ELSE
BEGIN
    PRINT 'IsLeader column already exists.';
END
GO

-- Add LeaderId column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND name = 'LeaderId')
BEGIN
    ALTER TABLE [dbo].[AiWorkers]
    ADD [LeaderId] INT NULL;
    PRINT 'Added LeaderId column.';
END
ELSE
BEGIN
    PRINT 'LeaderId column already exists.';
END
GO

-- Add foreign key constraint for Leader relationship
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_AiWorkers_Leader')
BEGIN
    ALTER TABLE [dbo].[AiWorkers]
    ADD CONSTRAINT [FK_AiWorkers_Leader]
    FOREIGN KEY ([LeaderId]) REFERENCES [dbo].[AiWorkers]([Id]);
    PRINT 'Added FK_AiWorkers_Leader foreign key.';
END
ELSE
BEGIN
    PRINT 'FK_AiWorkers_Leader foreign key already exists.';
END
GO

-- Assign workers to teams with leaders
-- Team 1: Backend Development (Sonnet models)
-- Team 2: Full-Stack Development (Opus models)
-- Team 3: Fast Tasks & Support (Haiku models)

PRINT 'Assigning workers to teams...';
GO

-- Team 1: Backend Development (AI_001 is leader)
UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Backend Development',
    [IsLeader] = 1,
    [LeaderId] = NULL
WHERE [WorkerId] = 'AI_001';

UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Backend Development',
    [IsLeader] = 0,
    [LeaderId] = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001')
WHERE [WorkerId] IN ('AI_002', 'AI_003', 'AI_004');

-- Team 2: Full-Stack Development (AI_005 is leader)
UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Full-Stack Development',
    [IsLeader] = 1,
    [LeaderId] = NULL
WHERE [WorkerId] = 'AI_005';

UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Full-Stack Development',
    [IsLeader] = 0,
    [LeaderId] = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005')
WHERE [WorkerId] IN ('AI_006', 'AI_007', 'AI_008');

-- Team 3: Fast Tasks & Support (AI_009 is leader)
UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Fast Tasks & Support',
    [IsLeader] = 1,
    [LeaderId] = NULL
WHERE [WorkerId] = 'AI_009';

UPDATE [dbo].[AiWorkers]
SET [TeamName] = 'Fast Tasks & Support',
    [IsLeader] = 0,
    [LeaderId] = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_009')
WHERE [WorkerId] IN ('AI_010', 'AI_011', 'AI_012');

PRINT 'Team assignments completed.';
GO

-- Verify the team structure
PRINT 'Team Structure:';
GO

SELECT
    w.WorkerId,
    w.ModelName,
    w.TeamName,
    w.IsLeader,
    CASE
        WHEN w.IsLeader = 1 THEN 'Team Leader ⭐'
        ELSE 'Team Member'
    END AS Role,
    l.WorkerId AS LeaderWorkerId,
    w.EnergyLevel,
    w.Status
FROM [dbo].[AiWorkers] w
LEFT JOIN [dbo].[AiWorkers] l ON w.LeaderId = l.Id
WHERE w.DeletedAt IS NULL
ORDER BY w.TeamName, w.IsLeader DESC, w.WorkerId;
GO

PRINT 'Team Structure Migration completed successfully!';
GO
