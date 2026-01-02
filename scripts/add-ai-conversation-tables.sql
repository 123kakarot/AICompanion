-- Migration: Add AI Conversation System Tables
-- Date: 2025-12-25
-- Purpose: Add ConversationThreads and ConversationMessages tables for AI-to-AI intelligent conversations

-- =============================================================================
-- 1. Create ConversationThreads Table
-- =============================================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ConversationThreads')
BEGIN
    CREATE TABLE ConversationThreads (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Topic NVARCHAR(500) NOT NULL,
        Type NVARCHAR(50) NOT NULL,
        InitiatorWorkerId INT NOT NULL,
        TeamName NVARCHAR(100) NULL,
        TaskId INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        ClosedAt DATETIME2 NULL,
        CreatedAt DATETIME2 NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,

        -- Foreign Keys
        CONSTRAINT FK_ConversationThreads_Initiator
            FOREIGN KEY (InitiatorWorkerId) REFERENCES AiWorkers(Id),
        CONSTRAINT FK_ConversationThreads_Task
            FOREIGN KEY (TaskId) REFERENCES Tasks(Id) ON DELETE SET NULL
    );

    -- Indexes
    CREATE INDEX IX_ConversationThreads_InitiatorWorkerId ON ConversationThreads(InitiatorWorkerId);
    CREATE INDEX IX_ConversationThreads_TaskId ON ConversationThreads(TaskId);
    CREATE INDEX IX_ConversationThreads_TeamName ON ConversationThreads(TeamName);
    CREATE INDEX IX_ConversationThreads_IsActive ON ConversationThreads(IsActive);
    CREATE INDEX IX_ConversationThreads_CreatedAt ON ConversationThreads(CreatedAt);

    PRINT 'ConversationThreads table created successfully.';
END
ELSE
BEGIN
    PRINT 'ConversationThreads table already exists.';
END
GO

-- =============================================================================
-- 2. Create ConversationMessages Table
-- =============================================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ConversationMessages')
BEGIN
    CREATE TABLE ConversationMessages (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ConversationThreadId INT NOT NULL,
        SenderWorkerId INT NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        CodeSnippet NVARCHAR(MAX) NULL,
        Intent NVARCHAR(50) NOT NULL,
        ParentMessageId INT NULL,
        CreatedAt DATETIME2 NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,

        -- Foreign Keys
        CONSTRAINT FK_ConversationMessages_Thread
            FOREIGN KEY (ConversationThreadId) REFERENCES ConversationThreads(Id) ON DELETE CASCADE,
        CONSTRAINT FK_ConversationMessages_Sender
            FOREIGN KEY (SenderWorkerId) REFERENCES AiWorkers(Id),
        CONSTRAINT FK_ConversationMessages_Parent
            FOREIGN KEY (ParentMessageId) REFERENCES ConversationMessages(Id) ON DELETE NO ACTION
    );

    -- Indexes
    CREATE INDEX IX_ConversationMessages_ConversationThreadId ON ConversationMessages(ConversationThreadId);
    CREATE INDEX IX_ConversationMessages_SenderWorkerId ON ConversationMessages(SenderWorkerId);
    CREATE INDEX IX_ConversationMessages_CreatedAt ON ConversationMessages(CreatedAt);
    CREATE INDEX IX_ConversationMessages_Intent ON ConversationMessages(Intent);

    PRINT 'ConversationMessages table created successfully.';
END
ELSE
BEGIN
    PRINT 'ConversationMessages table already exists.';
END
GO

-- =============================================================================
-- 3. Verify Tables
-- =============================================================================

PRINT '';
PRINT '=============================================================================';
PRINT 'Verification:';
PRINT '=============================================================================';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'ConversationThreads')
    PRINT '✓ ConversationThreads table exists';
ELSE
    PRINT '✗ ConversationThreads table missing';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'ConversationMessages')
    PRINT '✓ ConversationMessages table exists';
ELSE
    PRINT '✗ ConversationMessages table missing';

-- Check foreign keys
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ConversationThreads_Initiator')
    PRINT '✓ FK_ConversationThreads_Initiator exists';

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ConversationThreads_Task')
    PRINT '✓ FK_ConversationThreads_Task exists';

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ConversationMessages_Thread')
    PRINT '✓ FK_ConversationMessages_Thread exists';

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ConversationMessages_Sender')
    PRINT '✓ FK_ConversationMessages_Sender exists';

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ConversationMessages_Parent')
    PRINT '✓ FK_ConversationMessages_Parent exists';

PRINT '';
PRINT 'Migration completed successfully!';
PRINT '=============================================================================';
GO
