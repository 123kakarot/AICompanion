-- Migration: Add Task-Worker Assignment Relationship
-- Date: 2025-12-25
-- Description: Adds AssignedWorkerId column to Tasks table to track which worker is assigned to each task

USE aicompanion;
GO

PRINT 'Starting Task-Worker Assignment Migration...';
GO

-- Check if column already exists
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.tasks')
    AND name = 'AssignedWorkerId'
)
BEGIN
    PRINT 'Adding AssignedWorkerId column to tasks table...';

    -- Add the AssignedWorkerId column
    ALTER TABLE dbo.tasks
    ADD AssignedWorkerId INT NULL;

    PRINT 'AssignedWorkerId column added successfully.';

    -- Add foreign key constraint to AiWorkers
    PRINT 'Adding foreign key constraint...';
    ALTER TABLE dbo.tasks
    ADD CONSTRAINT FK_tasks_AiWorkers_AssignedWorkerId
    FOREIGN KEY (AssignedWorkerId) REFERENCES dbo.AiWorkers(Id)
    ON DELETE SET NULL;

    PRINT 'Foreign key constraint added successfully.';

    -- Add index for performance
    PRINT 'Adding index on AssignedWorkerId...';
    CREATE INDEX IX_tasks_AssignedWorkerId ON dbo.tasks(AssignedWorkerId);

    PRINT 'Index created successfully.';
END
ELSE
BEGIN
    PRINT 'AssignedWorkerId column already exists. Skipping...';
END
GO

-- Synchronize existing task assignments from AiWorkers to Tasks
PRINT 'Synchronizing existing task assignments...';

UPDATE t
SET t.AssignedWorkerId = w.Id
FROM dbo.tasks t
INNER JOIN dbo.AiWorkers w ON t.Id = w.AssignedTaskId
WHERE t.AssignedWorkerId IS NULL;

PRINT 'Task assignments synchronized.';
GO

-- Verification
PRINT 'Verifying migration...';
SELECT
    'Tasks table' AS [Table],
    COUNT(*) AS [Total Tasks],
    COUNT(AssignedWorkerId) AS [Assigned Tasks]
FROM dbo.tasks;

SELECT
    'AiWorkers table' AS [Table],
    COUNT(*) AS [Total Workers],
    COUNT(AssignedTaskId) AS [Workers With Tasks]
FROM dbo.AiWorkers;

SELECT
    w.WorkerId,
    w.Status,
    t.Title AS AssignedTask
FROM dbo.AiWorkers w
LEFT JOIN dbo.tasks t ON w.AssignedTaskId = t.Id
WHERE w.AssignedTaskId IS NOT NULL
ORDER BY w.WorkerId;

PRINT 'Task-Worker Assignment Migration completed successfully!';
GO
