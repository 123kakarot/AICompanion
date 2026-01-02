-- =============================================
-- Database Diagnostic Script
-- Checks if database, tables, and data exist
-- =============================================

-- Check if database exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'aicompanion')
BEGIN
    PRINT '✅ Database "aicompanion" exists';
    USE aicompanion;

    -- Check if AiWorkers table exists
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND type in (N'U'))
    BEGIN
        PRINT '✅ AiWorkers table exists';

        -- Check worker count
        DECLARE @WorkerCount INT;
        SELECT @WorkerCount = COUNT(*) FROM AiWorkers WHERE DeletedAt IS NULL;

        IF @WorkerCount > 0
        BEGIN
            PRINT '✅ Workers found: ' + CAST(@WorkerCount AS VARCHAR);

            -- Show workers
            SELECT
                WorkerId,
                ModelName,
                TeamName,
                IsLeader,
                Status,
                EnergyLevel
            FROM AiWorkers
            WHERE DeletedAt IS NULL
            ORDER BY TeamName, IsLeader DESC, WorkerId;
        END
        ELSE
        BEGIN
            PRINT '❌ NO WORKERS FOUND - Table is empty!';
            PRINT 'SOLUTION: Run scripts/create-ai-workers-table.sql to seed workers';
        END
    END
    ELSE
    BEGIN
        PRINT '❌ AiWorkers table DOES NOT EXIST!';
        PRINT 'SOLUTION: Run scripts/create-ai-workers-table.sql';
    END

    -- Check if team columns exist
    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AiWorkers]') AND name = 'TeamName')
    BEGIN
        PRINT '✅ Team columns exist (Phase 2 applied)';
    END
    ELSE
    BEGIN
        PRINT '⚠️  Team columns missing - Run scripts/add-ai-worker-teams.sql';
    END

    -- Check if AiSkills table exists
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AiSkills]') AND type in (N'U'))
    BEGIN
        DECLARE @SkillCount INT;
        SELECT @SkillCount = COUNT(*) FROM AiSkills;
        PRINT '✅ AiSkills table exists with ' + CAST(@SkillCount AS VARCHAR) + ' skills';
    END
    ELSE
    BEGIN
        PRINT '⚠️  AiSkills table missing - Run scripts/add-ai-communication-system.sql';
    END
END
ELSE
BEGIN
    PRINT '❌ Database "aicompanion" DOES NOT EXIST!';
    PRINT '';
    PRINT 'SOLUTION 1: Create database manually then run migration scripts:';
    PRINT '  CREATE DATABASE aicompanion;';
    PRINT '  Then run: scripts/create-ai-workers-table.sql';
    PRINT '';
    PRINT 'SOLUTION 2: Let EF Core auto-create:';
    PRINT '  Just run the application - it will auto-create database and seed workers';
END
GO
