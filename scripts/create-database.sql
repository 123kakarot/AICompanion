-- AICompanion Database Creation Script
-- SQL Server / Azure SQL
-- Run this script to create all tables and insert initial data

-- ============================================
-- DROP TABLES (if recreating)
-- ============================================
-- Uncomment if you need to recreate tables
/*
DROP TABLE IF EXISTS [qa_responses];
DROP TABLE IF EXISTS [messages];
DROP TABLE IF EXISTS [schedules];
DROP TABLE IF EXISTS [tasks];
DROP TABLE IF EXISTS [zalo_tokens];
DROP TABLE IF EXISTS [companion_states];
*/

CREATE DATABASE aicompanion;
GO
USE aicompanion;
GO

-- ============================================
-- CREATE TABLES
-- ============================================

-- companion_states: AI companion state and configuration
CREATE TABLE [companion_states] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL DEFAULT 'AICompanion',
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Resting',  -- Resting, Awake, Busy, Paused
    [LastWakeTime] DATETIME2 NULL,
    [LastRestTime] DATETIME2 NULL,
    [Metadata] NVARCHAR(MAX) NULL,    -- JSON as string
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- schedules: Companion behavior schedules (wake/rest/break times)
CREATE TABLE [schedules] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [CompanionId] INT NOT NULL,
    [Type] NVARCHAR(20) NOT NULL DEFAULT 'WakeUp',  -- WakeUp, Rest, Break, QuietHours, Custom
    [CronExpression] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [FK_schedules_companion_states] FOREIGN KEY ([CompanionId])
        REFERENCES [companion_states]([Id]) ON DELETE CASCADE
);

-- tasks: Task items managed by the companion (supports soft delete)
CREATE TABLE [tasks] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Title] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(2000) NULL,
    [Category] NVARCHAR(20) NOT NULL DEFAULT 'General',  -- General, Work, Personal, Urgent, Routine
    [Location] NVARCHAR(100) NULL,
    [Deadline] DATETIME2 NULL,
    [Priority] NVARCHAR(20) NOT NULL DEFAULT 'Normal',   -- Low, Normal, High, Critical
    [Status] NVARCHAR(20) NOT NULL DEFAULT 'Pending',    -- Pending, InProgress, Completed, Cancelled, OnHold
    [LastReminderAt] DATETIME2 NULL,
    [Notes] NVARCHAR(2000) NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [DeletedAt] DATETIME2 NULL           -- Soft delete
);

-- messages: Zalo OA message history
CREATE TABLE [messages] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [CompanionId] INT NOT NULL,
    [ZaloUserId] NVARCHAR(100) NOT NULL,
    [Direction] NVARCHAR(20) NOT NULL DEFAULT 'Inbound',  -- Inbound, Outbound
    [Content] NVARCHAR(5000) NOT NULL,
    [SentAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [IsRead] BIT NOT NULL DEFAULT 0,
    [Metadata] NVARCHAR(MAX) NULL,       -- JSON as string
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [FK_messages_companion_states] FOREIGN KEY ([CompanionId])
        REFERENCES [companion_states]([Id]) ON DELETE CASCADE
);

-- zalo_tokens: OAuth tokens for Zalo OA
CREATE TABLE [zalo_tokens] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [AccessToken] NVARCHAR(2000) NOT NULL,
    [RefreshToken] NVARCHAR(2000) NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- qa_responses: Q&A training data for rule-based AI responses
CREATE TABLE [qa_responses] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Keywords] NVARCHAR(500) NOT NULL,           -- Comma-separated keywords for matching
    [QuestionExample] NVARCHAR(500) NULL,        -- Example question for reference
    [Response] NVARCHAR(1000) NOT NULL,          -- Response text (supports {pending}, {overdue}, {time})
    [Category] NVARCHAR(50) NULL,                -- Category for organizing
    [Priority] INT NOT NULL DEFAULT 0,           -- Higher priority wins on multiple matches
    [IsActive] BIT NOT NULL DEFAULT 1,           -- Enable/disable responses
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- ============================================
-- CREATE INDEXES
-- ============================================
CREATE INDEX [IX_schedules_CompanionId_Type] ON [schedules]([CompanionId], [Type]);
CREATE INDEX [IX_tasks_Status] ON [tasks]([Status]);
CREATE INDEX [IX_tasks_DeletedAt] ON [tasks]([DeletedAt]);
CREATE INDEX [IX_tasks_Deadline] ON [tasks]([Deadline]);
CREATE INDEX [IX_tasks_Priority] ON [tasks]([Priority]);
CREATE INDEX [IX_messages_CompanionId] ON [messages]([CompanionId]);
CREATE INDEX [IX_messages_ZaloUserId] ON [messages]([ZaloUserId]);
CREATE INDEX [IX_messages_SentAt] ON [messages]([SentAt]);
CREATE INDEX [IX_messages_IsRead] ON [messages]([IsRead]);
CREATE INDEX [IX_zalo_tokens_ExpiresAt] ON [zalo_tokens]([ExpiresAt]);
CREATE INDEX [IX_qa_responses_IsActive] ON [qa_responses]([IsActive]);
CREATE INDEX [IX_qa_responses_Category] ON [qa_responses]([Category]);
CREATE INDEX [IX_qa_responses_Priority] ON [qa_responses]([Priority]);

-- ============================================
-- INSERT INITIAL DATA
-- ============================================

-- Insert default CompanionState (required for app to function)
INSERT INTO [companion_states] ([Name], [Status], [CreatedAt], [UpdatedAt])
VALUES ('AICompanion', 'Resting', GETUTCDATE(), GETUTCDATE());

-- Get the CompanionState ID for schedule references
DECLARE @CompanionId INT = SCOPE_IDENTITY();

-- Insert default schedules (weekdays 8am wake, 10pm rest)
INSERT INTO [schedules] ([CompanionId], [Type], [CronExpression], [Description], [IsActive])
VALUES
    (@CompanionId, 'WakeUp', '0 8 * * 1-5', 'Wake up weekdays at 8:00 AM', 1),
    (@CompanionId, 'Rest', '0 22 * * 1-5', 'Rest weekdays at 10:00 PM', 1);

-- ============================================
-- INSERT DEMO TASKS
-- ============================================
INSERT INTO [tasks] ([Title], [Description], [Category], [Location], [Deadline], [Priority], [Status], [Notes])
VALUES
    -- Work tasks
    ('Review pull request #42', 'Review the authentication refactor PR from team', 'Work', 'Office', DATEADD(DAY, 1, GETUTCDATE()), 'High', 'Pending', 'Check security implications'),
    ('Complete project report', 'Write Q4 progress report for stakeholders', 'Work', 'Office', DATEADD(DAY, 3, GETUTCDATE()), 'Normal', 'InProgress', 'Include charts and metrics'),
    ('Team meeting preparation', 'Prepare slides for Monday standup', 'Work', 'Office', DATEADD(DAY, 2, GETUTCDATE()), 'Normal', 'Pending', NULL),

    -- Personal tasks
    ('Buy groceries', 'Milk, eggs, bread, vegetables, fruits', 'Personal', 'Supermarket', DATEADD(DAY, 1, GETUTCDATE()), 'Normal', 'Pending', 'Check fridge before going'),
    ('Schedule dentist appointment', 'Annual checkup overdue', 'Personal', 'Home', DATEADD(DAY, 7, GETUTCDATE()), 'Low', 'Pending', 'Call clinic in morning'),
    ('Pay electricity bill', 'Due date approaching', 'Personal', 'Home', DATEADD(DAY, 5, GETUTCDATE()), 'High', 'Pending', 'Online banking'),

    -- Urgent tasks
    ('Fix production bug', 'Users reporting login issues on mobile app', 'Urgent', 'Office', DATEADD(HOUR, 4, GETUTCDATE()), 'Critical', 'InProgress', 'Check auth service logs'),
    ('Call client about contract', 'Urgent discussion needed on contract terms', 'Urgent', 'Office', DATEADD(HOUR, 2, GETUTCDATE()), 'Critical', 'Pending', 'Prepare negotiation points'),

    -- Routine tasks
    ('Daily standup', 'Team sync meeting every morning', 'Routine', 'Office', NULL, 'Normal', 'Completed', 'Recurring daily'),
    ('Weekly backup check', 'Verify backup systems are running correctly', 'Routine', 'Office', DATEADD(DAY, 7, GETUTCDATE()), 'Low', 'Pending', 'Check cloud storage too'),
    ('Exercise', 'Go to gym or run 5km', 'Routine', 'Gym', NULL, 'Normal', 'Pending', 'At least 3 times per week'),

    -- General tasks
    ('Learn new framework', 'Study Blazor for upcoming project', 'General', 'Home', DATEADD(DAY, 14, GETUTCDATE()), 'Low', 'Pending', 'Complete tutorials'),
    ('Organize desk', 'Clean up workspace and organize cables', 'General', 'Office', DATEADD(DAY, 3, GETUTCDATE()), 'Low', 'Pending', NULL);

-- ============================================
-- INSERT Q&A TRAINING DATA
-- ============================================
INSERT INTO [qa_responses] ([Keywords], [QuestionExample], [Response], [Category], [Priority], [IsActive])
VALUES
    -- Greetings (high priority)
    ('hello,hi,hey,xin chào,chào', 'Hello!', '👋 Hello! How can I help you today?', 'greeting', 10, 1),
    ('good morning,chào buổi sáng', 'Good morning!', '🌅 Good morning! Ready to be productive today?', 'greeting', 10, 1),
    ('good afternoon,chào buổi chiều', 'Good afternoon!', '☀️ Good afternoon! How is your day going?', 'greeting', 10, 1),
    ('good evening,chào buổi tối', 'Good evening!', '🌙 Good evening! Wrapping up for the day?', 'greeting', 10, 1),
    ('good night,bye,goodbye,tạm biệt', 'Goodbye!', '🌙 Goodbye! Have a great rest!', 'greeting', 10, 1),
    ('thank,thanks,cảm ơn', 'Thank you!', '😊 You''re welcome! Happy to help!', 'greeting', 10, 1),

    -- Task queries
    ('today,work,do today,việc hôm nay,công việc', 'What do I have today?', '📋 You have {pending} pending tasks. {overdue} are overdue. Let''s get started!', 'tasks', 5, 1),
    ('how many,task,todo,bao nhiêu,việc', 'How many tasks?', '📊 You have {pending} pending tasks and {overdue} overdue.', 'tasks', 5, 1),
    ('overdue,late,deadline,quá hạn,trễ', 'Any overdue tasks?', '⚠️ You have {overdue} overdue task(s). Please check and prioritize them!', 'tasks', 5, 1),
    ('pending,remaining,left,còn lại', 'What tasks are left?', '📝 {pending} task(s) remaining. Keep going!', 'tasks', 5, 1),
    ('status,progress,how am i,tiến độ', 'How am I doing?', '👍 {pending} pending, {overdue} overdue. You''re making progress!', 'tasks', 5, 1),

    -- Help & info
    ('help,what can you,giúp,hỗ trợ', 'What can you do?', '💡 I can tell you about your tasks, deadlines, and status. Try asking: "What''s my work today?" or "How many tasks?"', 'help', 3, 1),
    ('who are you,your name,tên,bạn là ai', 'Who are you?', '🤖 I''m your AI Companion! I help you manage tasks and stay productive.', 'help', 3, 1),
    ('time,what time,mấy giờ', 'What time is it?', '🕐 It''s {time}. Time to be productive!', 'help', 3, 1),

    -- Motivation
    ('motivat,tired,lazy,mệt,lười', 'I feel tired', '💪 You can do it! Take it one task at a time. Start with the easiest one!', 'motivation', 2, 1),
    ('stressed,overwhelmed,áp lực', 'I feel stressed', '🌟 Take a deep breath! Break big tasks into smaller ones. You''ve got this!', 'motivation', 2, 1),
    ('bored,nothing to do,chán', 'I''m bored', '🎯 Perfect time to learn something new or tackle that task you''ve been avoiding!', 'motivation', 2, 1),

    -- Fun responses
    ('joke,funny,laugh,cười,vui', 'Tell me a joke', '😄 Why do programmers prefer dark mode? Because light attracts bugs! 🐛', 'fun', 1, 1),
    ('weather,thời tiết', 'How''s the weather?', '☁️ I''m an indoor AI, but I hope it''s nice outside! Focus on your tasks for now.', 'fun', 1, 1),
    ('love,yêu', 'I love you', '❤️ Aww! I care about your productivity too! Let''s get those tasks done!', 'fun', 1, 1);

PRINT 'Database setup completed successfully!';
PRINT 'Tables created: companion_states, schedules, tasks, messages, zalo_tokens, qa_responses';
PRINT 'Initial CompanionState ID: ' + CAST(@CompanionId AS NVARCHAR);
PRINT 'Demo tasks inserted: 13 tasks';
PRINT 'Q&A responses inserted: 20 responses';
