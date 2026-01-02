-- ============================================================================
-- Migration: Add Task Queue Management Fields
-- Date: 2026-01-01
-- Description: Adds queue position, timestamps, and cancellation support
--              for multi-task queuing per AI worker
-- ============================================================================

-- Add new columns to Tasks table
ALTER TABLE Tasks
ADD
    QueuePosition INT NULL,
    AssignedAt DATETIME2 NULL,
    StartedAt DATETIME2 NULL,
    CompletedAt DATETIME2 NULL,
    CancellationReason NVARCHAR(500) NULL;
GO

-- Create composite index for worker queue queries (with filter)
CREATE NONCLUSTERED INDEX IX_Tasks_WorkerQueue
ON Tasks (AssignedWorkerId, QueuePosition)
WHERE AssignedWorkerId IS NOT NULL AND DeletedAt IS NULL;
GO

-- Create composite index for worker status queries with includes
CREATE NONCLUSTERED INDEX IX_Tasks_WorkerStatus
ON Tasks (AssignedWorkerId, Status)
INCLUDE (ProjectId, Priority, AssignedAt)
WHERE DeletedAt IS NULL;
GO

-- Migrate existing assigned tasks to have queue position 1
UPDATE Tasks
SET
    QueuePosition = 1,
    AssignedAt = GETUTCDATE()
WHERE
    AssignedWorkerId IS NOT NULL
    AND DeletedAt IS NULL
    AND Status IN ('Pending', 'InProgress');
GO

PRINT 'Migration completed: Task queue fields added successfully';
GO
