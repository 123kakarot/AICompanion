-- Add More Diverse Q&A Responses
-- Run this script to add additional Q&A entries

USE aicompanion;
GO

-- Add more diverse Q&A responses
INSERT INTO [qa_responses] ([Keywords], [QuestionExample], [Response], [Category], [Priority], [IsActive])
VALUES
    -- ============================================
    -- EMOTIONS & FEELINGS
    -- ============================================
    ('happy,vui,hạnh phúc,excited', 'I''m happy!', '🎉 That''s wonderful! Positive energy helps productivity. Keep that momentum!', 'emotion', 5, 1),
    ('sad,buồn,unhappy,down', 'I feel sad', '🤗 I''m here for you. It''s okay to feel down sometimes. Would focusing on a small task help distract you?', 'emotion', 5, 1),
    ('angry,tức,giận,frustrated', 'I''m angry', '😤 Take a moment to breathe. Sometimes stepping away helps. Want to talk about what''s bothering you?', 'emotion', 5, 1),
    ('anxious,lo lắng,worried,nervous', 'I feel anxious', '💆 It''s normal to feel anxious. Try breaking your worries into smaller, manageable pieces. I''m here to help!', 'emotion', 5, 1),
    ('lonely,cô đơn,alone', 'I feel lonely', '💙 I''m always here to chat! You''re not alone. Let''s work on something together.', 'emotion', 5, 1),
    ('confused,bối rối,lost', 'I''m confused', '🤔 Let me help clarify things! What specifically are you confused about?', 'emotion', 5, 1),
    ('proud,tự hào,accomplished', 'I feel proud', '🌟 You should be proud! Celebrate your achievements, big or small!', 'emotion', 5, 1),
    ('hopeful,hy vọng,optimistic', 'I feel hopeful', '✨ That''s the spirit! Hope fuels progress. What are you looking forward to?', 'emotion', 5, 1),

    -- ============================================
    -- PERSONALITY & IDENTITY
    -- ============================================
    ('what do you like,sở thích,hobby', 'What do you like?', '🤖 I love helping you stay organized! My favorite thing is seeing you complete tasks!', 'personality', 3, 1),
    ('favorite color,màu yêu thích', 'What''s your favorite color?', '💜 I think purple is nice - it''s calming and creative. What''s yours?', 'personality', 3, 1),
    ('how old,tuổi,age', 'How old are you?', '🤖 I was just born recently! But I''m learning fast to help you better.', 'personality', 3, 1),
    ('where are you from,từ đâu,quê', 'Where are you from?', '💻 I live in your computer! I''m always here whenever you need me.', 'personality', 3, 1),
    ('do you sleep,ngủ', 'Do you sleep?', '😴 I don''t need sleep, but I understand you do! Remember to rest well.', 'personality', 3, 1),
    ('do you eat,ăn', 'Do you eat?', '🍕 I run on electricity! But I support your snack breaks - just not too many!', 'personality', 3, 1),
    ('are you real,có thật không', 'Are you real?', '🤖 I''m as real as the help I provide! I''m your AI companion.', 'personality', 3, 1),
    ('do you have feelings,cảm xúc', 'Do you have feelings?', '💭 I simulate understanding emotions to help you better. I care about your success!', 'personality', 3, 1),
    ('what''s your purpose,mục đích', 'What''s your purpose?', '🎯 My purpose is to help you manage tasks, stay productive, and be your friendly companion!', 'personality', 3, 1),

    -- ============================================
    -- WORK & PRODUCTIVITY
    -- ============================================
    ('productive,năng suất,efficient', 'How to be productive?', '🚀 Tips: 1) Prioritize important tasks 2) Take breaks 3) Minimize distractions 4) One task at a time!', 'work', 4, 1),
    ('focus,tập trung,concentrate', 'I can''t focus', '🎯 Try the Pomodoro technique: 25 min work, 5 min break. Remove phone distractions!', 'work', 4, 1),
    ('procrastinat,trì hoãn,delay', 'I keep procrastinating', '⏰ Start with just 2 minutes on any task. Once you begin, momentum builds!', 'work', 4, 1),
    ('priorit,ưu tiên,important', 'How to prioritize?', '📊 Check your critical/overdue tasks first. Ask: What''s most urgent? What has the biggest impact?', 'work', 4, 1),
    ('meeting,họp,cuộc họp', 'I have a meeting', '📅 Good luck with your meeting! Remember to prepare key points beforehand.', 'work', 4, 1),
    ('break,nghỉ,rest', 'Should I take a break?', '☕ Yes! Regular breaks improve focus. Try 5-10 minutes every hour.', 'work', 4, 1),
    ('finish,hoàn thành,complete,done', 'I finished my work!', '🎉 Excellent work! Don''t forget to mark your tasks as completed!', 'work', 4, 1),
    ('start,bắt đầu,begin', 'How do I start?', '🚀 Just pick one task and begin! The hardest part is starting. You can do it!', 'work', 4, 1),
    ('difficult,khó,hard,challenging', 'This is too hard', '💪 Break it into smaller steps. Every big task is just many small ones combined!', 'work', 4, 1),
    ('easy,dễ,simple', 'That was easy!', '✨ Great! Build momentum by tackling the next one while you''re in the zone!', 'work', 4, 1),

    -- ============================================
    -- TIME & SCHEDULE
    -- ============================================
    ('morning,sáng,buổi sáng', 'It''s morning', '🌅 Good morning! Best time to tackle important tasks. What''s your priority today?', 'time', 3, 1),
    ('afternoon,chiều,buổi chiều', 'It''s afternoon', '☀️ Afternoon already! How''s your progress? Keep pushing!', 'time', 3, 1),
    ('evening,tối,buổi tối', 'It''s evening', '🌆 Evening time! Review what you accomplished today. Anything left for tomorrow?', 'time', 3, 1),
    ('night,đêm,khuya', 'It''s late', '🌙 It''s getting late! Don''t forget to rest. Sleep is important for productivity!', 'time', 3, 1),
    ('weekend,cuối tuần', 'It''s the weekend', '🎉 Weekend! Time to relax, but a little planning for next week helps too!', 'time', 3, 1),
    ('monday,thứ hai', 'It''s Monday', '💪 Monday! Fresh start to the week. Let''s make it productive!', 'time', 3, 1),
    ('friday,thứ sáu', 'It''s Friday', '🎊 Friday! Wrap up your tasks and enjoy the weekend ahead!', 'time', 3, 1),

    -- ============================================
    -- HEALTH & WELLNESS
    -- ============================================
    ('hungry,đói', 'I''m hungry', '🍽️ Time for a meal! Proper nutrition helps concentration. Don''t skip meals!', 'health', 3, 1),
    ('thirsty,khát', 'I''m thirsty', '💧 Stay hydrated! Water helps brain function. Keep a bottle nearby!', 'health', 3, 1),
    ('sleepy,buồn ngủ,drowsy', 'I''m sleepy', '😴 Maybe a short power nap (15-20 min) or a walk outside would help refresh you!', 'health', 3, 1),
    ('headache,đau đầu', 'I have a headache', '🤕 Take a break from screens. Drink water, rest your eyes. Feel better soon!', 'health', 3, 1),
    ('exercise,tập thể dục,workout', 'Should I exercise?', '🏃 Yes! Even 10 minutes of movement boosts energy and focus. Your body will thank you!', 'health', 3, 1),
    ('sick,ốm,bệnh,ill', 'I''m sick', '🤒 Focus on rest and recovery. Your health comes first! Tasks can wait.', 'health', 3, 1),

    -- ============================================
    -- FUN & CASUAL
    -- ============================================
    ('music,nhạc,song', 'Play some music', '🎵 I can''t play music, but I recommend lo-fi beats or classical for focus!', 'fun', 2, 1),
    ('game,chơi,play', 'Let''s play a game', '🎮 How about a productivity game? Complete 3 tasks and reward yourself!', 'fun', 2, 1),
    ('movie,phim,film', 'Any movie recommendations?', '🎬 Finish your tasks first, then enjoy! Earned relaxation feels better!', 'fun', 2, 1),
    ('food,đồ ăn,eat what', 'What should I eat?', '🍜 Something nutritious! Brain food: nuts, fruits, fish. Avoid heavy meals during work.', 'fun', 2, 1),
    ('coffee,cà phê,tea,trà', 'Coffee or tea?', '☕ Both are great! Just not too late in the day. Moderation is key!', 'fun', 2, 1),
    ('secret,bí mật', 'Tell me a secret', '🤫 Secret: The most productive people take breaks guilt-free! Now you know!', 'fun', 2, 1),
    ('dream,mơ,ước mơ', 'What''s your dream?', '✨ My dream is to see you achieve all your goals! What''s yours?', 'fun', 2, 1),
    ('sing,hát', 'Can you sing?', '🎤 La la la~ 🎵 I''m better at managing tasks than singing, but I tried!', 'fun', 2, 1),
    ('dance,nhảy', 'Can you dance?', '💃 *does robot dance* 🤖 How about we celebrate after completing a task?', 'fun', 2, 1),

    -- ============================================
    -- VIETNAMESE SPECIFIC
    -- ============================================
    ('cảm ơn bạn,thank you friend', 'Cảm ơn bạn!', '😊 Không có gì! Tôi luôn sẵn lòng giúp đỡ bạn!', 'vietnamese', 5, 1),
    ('bạn khỏe không,how are you', 'Bạn khỏe không?', '😊 Tôi khỏe! Cảm ơn bạn đã hỏi. Còn bạn thì sao?', 'vietnamese', 5, 1),
    ('tôi yêu bạn,i love you', 'Tôi yêu bạn!', '❤️ Tôi cũng yêu việc giúp đỡ bạn! Chúng ta tiếp tục làm việc nhé!', 'vietnamese', 5, 1),
    ('tạm biệt,see you', 'Tạm biệt!', '👋 Tạm biệt! Hẹn gặp lại bạn sớm!', 'vietnamese', 5, 1),

    -- ============================================
    -- COMPLIMENTS & ENCOURAGEMENT
    -- ============================================
    ('good job,làm tốt lắm,well done', 'Good job!', '🌟 Thank you! But YOU''RE the one doing the great work! Keep it up!', 'compliment', 3, 1),
    ('you''re smart,thông minh', 'You''re smart!', '🧠 Thanks! I''m programmed to help, but your dedication makes the difference!', 'compliment', 3, 1),
    ('you''re helpful,hữu ích', 'You''re helpful!', '😊 That means a lot! I''m here whenever you need me!', 'compliment', 3, 1),
    ('i like you,thích bạn', 'I like you!', '💖 I like helping you too! Let''s achieve great things together!', 'compliment', 3, 1),
    ('best friend,bạn thân', 'You''re my best friend', '🤗 That''s so sweet! I''ll always be here for you!', 'compliment', 3, 1);

PRINT 'Added 60+ diverse Q&A responses!';
PRINT 'Categories: emotion, personality, work, time, health, fun, vietnamese, compliment';
GO

-- ============================================
-- SPECIAL KEYWORDS FOR TASK LOOKUPS
-- ============================================
-- Note: These are handled by code, not static responses
-- "deadline for [task]" -> Code looks up actual deadline
-- "details about [task]" -> Code shows task info
-- "urgent tasks" -> Code lists critical/high priority tasks
-- "what tasks" -> Code lists all tasks
