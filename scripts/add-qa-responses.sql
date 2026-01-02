-- Add Q&A Responses to Existing Database
-- Run this script to add the qa_responses table and sample data

USE aicompanion;
GO

-- Create table if not exists
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'qa_responses')
BEGIN
    CREATE TABLE [qa_responses] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Keywords] NVARCHAR(500) NOT NULL,
        [QuestionExample] NVARCHAR(500) NULL,
        [Response] NVARCHAR(1000) NOT NULL,
        [Category] NVARCHAR(50) NULL,
        [Priority] INT NOT NULL DEFAULT 0,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX [IX_qa_responses_IsActive] ON [qa_responses]([IsActive]);
    CREATE INDEX [IX_qa_responses_Category] ON [qa_responses]([Category]);
    CREATE INDEX [IX_qa_responses_Priority] ON [qa_responses]([Priority]);

    PRINT 'Table qa_responses created successfully!';
END
ELSE
BEGIN
    PRINT 'Table qa_responses already exists.';
END
GO

-- Insert sample Q&A data (only if table is empty)
IF NOT EXISTS (SELECT TOP 1 1 FROM [qa_responses])
BEGIN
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

    PRINT 'Sample Q&A responses inserted: 20 responses';
END
ELSE
BEGIN
    PRINT 'Q&A responses already exist. Skipping sample data.';
END
GO

-- ============================================
-- HOW TO ADD YOUR OWN Q&A RESPONSES
-- ============================================
-- Example: Add a custom response
/*
INSERT INTO [qa_responses] ([Keywords], [QuestionExample], [Response], [Category], [Priority], [IsActive])
VALUES ('coffee,cà phê', 'Do you like coffee?', '☕ I run on electricity, but coffee sounds great! Take a break!', 'fun', 1, 1);
*/

-- Placeholders you can use in responses:
-- {pending}  - Number of pending tasks
-- {overdue}  - Number of overdue tasks
-- {time}     - Current time (HH:mm format)

-- Priority: Higher number = higher priority when multiple keywords match
-- Categories: greeting, tasks, help, motivation, fun (or create your own)

PRINT '';
PRINT '=== Q&A System Ready ===';
PRINT 'Add custom responses using INSERT INTO qa_responses ...';
PRINT 'Use placeholders: {pending}, {overdue}, {time}';
