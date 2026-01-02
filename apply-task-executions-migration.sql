-- Migration: AddTaskExecutionsTable
-- Date: 2026-01-01

USE aicompanion;
GO

-- Check if table already exists
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TaskExecutions')
BEGIN
    CREATE TABLE TaskExecutions (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TaskId INT NOT NULL,
        WorkerId INT NOT NULL,
        InterpretedType NVARCHAR(50) NOT NULL,
        InterpretedParameters NVARCHAR(MAX) NULL,
        OutputPath NVARCHAR(500) NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
        ErrorMessage NVARCHAR(MAX) NULL,
        RetryCount INT NOT NULL DEFAULT 0,
        StartedAt DATETIME2 NOT NULL,
        CompletedAt DATETIME2 NULL,
        DurationMs INT NULL,
        EnergyConsumed INT NOT NULL DEFAULT 5,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT FK_TaskExecutions_Tasks_TaskId
            FOREIGN KEY (TaskId)
            REFERENCES Tasks(Id)
            ON DELETE CASCADE,

        CONSTRAINT FK_TaskExecutions_AiWorkers_WorkerId
            FOREIGN KEY (WorkerId)
            REFERENCES AiWorkers(Id)
            ON DELETE NO ACTION
    );

    -- Create indexes
    CREATE INDEX IX_TaskExecutions_TaskId ON TaskExecutions(TaskId);
    CREATE INDEX IX_TaskExecutions_WorkerId ON TaskExecutions(WorkerId);
    CREATE INDEX IX_TaskExecutions_Status ON TaskExecutions(Status);
    CREATE INDEX IX_TaskExecutions_StartedAt ON TaskExecutions(StartedAt);

    PRINT 'TaskExecutions table created successfully';
END
ELSE
BEGIN
    PRINT 'TaskExecutions table already exists';
END
GO
