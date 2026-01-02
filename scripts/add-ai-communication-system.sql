-- =============================================
-- Add Inter-AI Communication System
-- Database: aicompanion
-- Phase 3: Inter-AI Communication
-- =============================================

USE aicompanion;
GO

PRINT 'Starting Inter-AI Communication System Migration...';
GO

-- =============================================
-- Create AiCommunications Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AiCommunications]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AiCommunications] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [FromWorkerId] INT NOT NULL,
        [ToWorkerId] INT NULL, -- NULL = broadcast message
        [MessageType] NVARCHAR(50) NOT NULL, -- TaskOffer, Response, Update, Complete, Query
        [Content] NVARCHAR(MAX) NOT NULL,
        [TaskId] INT NULL,
        [CapabilityScore] INT NULL, -- 0-100 for Response messages
        [IsRead] BIT NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME2(7) NOT NULL,
        [UpdatedAt] DATETIME2(7) NOT NULL,
        CONSTRAINT [PK_AiCommunications] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AiCommunications_FromWorker] FOREIGN KEY([FromWorkerId]) REFERENCES [dbo].[AiWorkers]([Id]),
        CONSTRAINT [FK_AiCommunications_ToWorker] FOREIGN KEY([ToWorkerId]) REFERENCES [dbo].[AiWorkers]([Id]),
        CONSTRAINT [FK_AiCommunications_Task] FOREIGN KEY([TaskId]) REFERENCES [dbo].[Tasks]([Id]) ON DELETE SET NULL
    );

    CREATE INDEX [IX_AiCommunications_FromWorkerId] ON [dbo].[AiCommunications]([FromWorkerId]);
    CREATE INDEX [IX_AiCommunications_ToWorkerId] ON [dbo].[AiCommunications]([ToWorkerId]);
    CREATE INDEX [IX_AiCommunications_TaskId] ON [dbo].[AiCommunications]([TaskId]);
    CREATE INDEX [IX_AiCommunications_MessageType] ON [dbo].[AiCommunications]([MessageType]);
    CREATE INDEX [IX_AiCommunications_CreatedAt] ON [dbo].[AiCommunications]([CreatedAt]);

    PRINT 'AiCommunications table created successfully.';
END
ELSE
BEGIN
    PRINT 'AiCommunications table already exists.';
END
GO

-- =============================================
-- Create AiSkills Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AiSkills]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AiSkills] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [WorkerId] INT NOT NULL,
        [SkillName] NVARCHAR(100) NOT NULL,
        [ProficiencyLevel] INT NOT NULL, -- 1-10
        [TasksCompleted] INT NOT NULL DEFAULT 0,
        [SuccessRate] DECIMAL(5,2) NOT NULL DEFAULT 0.00, -- 0.00-100.00%
        [CreatedAt] DATETIME2(7) NOT NULL,
        [UpdatedAt] DATETIME2(7) NOT NULL,
        CONSTRAINT [PK_AiSkills] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AiSkills_Worker] FOREIGN KEY([WorkerId]) REFERENCES [dbo].[AiWorkers]([Id]) ON DELETE CASCADE,
        CONSTRAINT [UQ_AiSkills_WorkerSkill] UNIQUE([WorkerId], [SkillName])
    );

    CREATE INDEX [IX_AiSkills_SkillName] ON [dbo].[AiSkills]([SkillName]);
    CREATE INDEX [IX_AiSkills_ProficiencyLevel] ON [dbo].[AiSkills]([ProficiencyLevel]);

    PRINT 'AiSkills table created successfully.';
END
ELSE
BEGIN
    PRINT 'AiSkills table already exists.';
END
GO

-- =============================================
-- Create TaskRequirements Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TaskRequirements]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[TaskRequirements] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [TaskId] INT NOT NULL,
        [RequiredSkill] NVARCHAR(100) NOT NULL,
        [MinimumProficiency] INT NOT NULL, -- 1-10
        [Weight] INT NOT NULL DEFAULT 5, -- 1-10, importance of this skill
        [CreatedAt] DATETIME2(7) NOT NULL,
        [UpdatedAt] DATETIME2(7) NOT NULL,
        CONSTRAINT [PK_TaskRequirements] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_TaskRequirements_Task] FOREIGN KEY([TaskId]) REFERENCES [dbo].[Tasks]([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_TaskRequirements_TaskId] ON [dbo].[TaskRequirements]([TaskId]);
    CREATE INDEX [IX_TaskRequirements_RequiredSkill] ON [dbo].[TaskRequirements]([RequiredSkill]);

    PRINT 'TaskRequirements table created successfully.';
END
ELSE
BEGIN
    PRINT 'TaskRequirements table already exists.';
END
GO

-- =============================================
-- Seed AI Worker Skills
-- =============================================
PRINT 'Seeding AI worker skills...';
GO

DECLARE @Now DATETIME2(7) = GETUTCDATE();

-- Backend Development Team Skills (Sonnet models)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AiSkills] WHERE WorkerId = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001'))
BEGIN
    INSERT INTO [dbo].[AiSkills] ([WorkerId], [SkillName], [ProficiencyLevel], [TasksCompleted], [SuccessRate], [CreatedAt], [UpdatedAt])
    SELECT Id, 'Backend Development', 9, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001' UNION ALL
    SELECT Id, 'API Development', 9, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001' UNION ALL
    SELECT Id, 'Database Design', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001' UNION ALL
    SELECT Id, 'Authentication', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_001' UNION ALL

    SELECT Id, 'Backend Development', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_002' UNION ALL
    SELECT Id, 'API Development', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_002' UNION ALL
    SELECT Id, 'Testing', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_002' UNION ALL

    SELECT Id, 'Backend Development', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_003' UNION ALL
    SELECT Id, 'Database Design', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_003' UNION ALL

    SELECT Id, 'Backend Development', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_004' UNION ALL
    SELECT Id, 'Testing', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_004';

    PRINT 'Backend team skills seeded.';
END

-- Full-Stack Development Team Skills (Opus models)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AiSkills] WHERE WorkerId = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005'))
BEGIN
    INSERT INTO [dbo].[AiSkills] ([WorkerId], [SkillName], [ProficiencyLevel], [TasksCompleted], [SuccessRate], [CreatedAt], [UpdatedAt])
    SELECT Id, 'Frontend Development', 9, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005' UNION ALL
    SELECT Id, 'Backend Development', 9, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005' UNION ALL
    SELECT Id, 'UI/UX Design', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005' UNION ALL
    SELECT Id, 'Database Design', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_005' UNION ALL

    SELECT Id, 'Frontend Development', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_006' UNION ALL
    SELECT Id, 'Backend Development', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_006' UNION ALL
    SELECT Id, 'Testing', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_006' UNION ALL

    SELECT Id, 'Frontend Development', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_007' UNION ALL
    SELECT Id, 'UI/UX Design', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_007' UNION ALL

    SELECT Id, 'Frontend Development', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_008' UNION ALL
    SELECT Id, 'Backend Development', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_008';

    PRINT 'Full-stack team skills seeded.';
END

-- Fast Tasks & Support Team Skills (Haiku models)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AiSkills] WHERE WorkerId = (SELECT Id FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_009'))
BEGIN
    INSERT INTO [dbo].[AiSkills] ([WorkerId], [SkillName], [ProficiencyLevel], [TasksCompleted], [SuccessRate], [CreatedAt], [UpdatedAt])
    SELECT Id, 'Testing', 9, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_009' UNION ALL
    SELECT Id, 'Documentation', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_009' UNION ALL
    SELECT Id, 'Bug Fixing', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_009' UNION ALL

    SELECT Id, 'Testing', 8, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_010' UNION ALL
    SELECT Id, 'Documentation', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_010' UNION ALL

    SELECT Id, 'Bug Fixing', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_011' UNION ALL
    SELECT Id, 'Testing', 7, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_011' UNION ALL

    SELECT Id, 'Documentation', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_012' UNION ALL
    SELECT Id, 'Testing', 6, 0, 0.00, @Now, @Now FROM [dbo].[AiWorkers] WHERE WorkerId = 'AI_012';

    PRINT 'Fast tasks team skills seeded.';
END
GO

-- =============================================
-- Verification Queries
-- =============================================
PRINT 'Verification: AI Worker Skills';
GO

SELECT
    w.WorkerId,
    w.TeamName,
    s.SkillName,
    s.ProficiencyLevel,
    s.TasksCompleted,
    s.SuccessRate
FROM [dbo].[AiWorkers] w
INNER JOIN [dbo].[AiSkills] s ON w.Id = s.WorkerId
ORDER BY w.TeamName, w.IsLeader DESC, w.WorkerId, s.SkillName;
GO

PRINT 'Inter-AI Communication System Migration completed successfully!';
GO
