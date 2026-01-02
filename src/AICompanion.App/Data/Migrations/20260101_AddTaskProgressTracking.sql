-- Add progress tracking fields to Tasks table
-- Date: 2026-01-01
-- Purpose: Enable real-time progress monitoring for task execution

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Check if columns already exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'ProgressPercentage')
BEGIN
    -- Add progress tracking columns
    ALTER TABLE Tasks ADD
        ProgressPercentage INT NOT NULL DEFAULT 0,
        StatusMessage NVARCHAR(500) NULL,
        EstimatedCompletionTime DATETIME2 NULL,
        OutputPath NVARCHAR(MAX) NULL;

    PRINT 'Progress tracking columns added';
END
ELSE
BEGIN
    PRINT 'Progress tracking columns already exist';
END
GO

-- Add check constraint for progress percentage (0-100)
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Tasks_ProgressPercentage')
BEGIN
    ALTER TABLE Tasks ADD CONSTRAINT CK_Tasks_ProgressPercentage
        CHECK (ProgressPercentage >= 0 AND ProgressPercentage <= 100);

    PRINT 'Progress percentage constraint added';
END
GO

-- Create index for querying tasks by progress
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_Progress' AND object_id = OBJECT_ID('Tasks'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tasks_Progress
    ON Tasks (ProgressPercentage, Status)
    INCLUDE (StatusMessage, EstimatedCompletionTime)
    WHERE DeletedAt IS NULL;

    PRINT 'Progress index created';
END
GO

PRINT 'Task progress tracking migration completed successfully';
