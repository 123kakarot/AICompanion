using AICompanion.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Data;

/// <summary>
/// Seeds Q&A training data into the database on startup.
/// </summary>
public static class QaDataSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger? logger = null)
    {
        // Check if already seeded
        if (await context.QaResponses.AnyAsync())
        {
            logger?.LogDebug("Q&A data already seeded, skipping.");
            return;
        }

        logger?.LogInformation("Seeding Q&A training data...");

        var responses = GetSeedData();
        await context.QaResponses.AddRangeAsync(responses);
        await context.SaveChangesAsync();

        logger?.LogInformation("Seeded {Count} Q&A responses", responses.Count);
    }

    private static List<QaResponse> GetSeedData()
    {
        return new List<QaResponse>
        {
            // ========== GREETINGS (Vietnamese & English) ==========
            new() { Keywords = "good morning,chào buổi sáng,sáng tốt lành,buổi sáng,chào sáng", QuestionExample = "Good morning!", Response = "🌅 Chào buổi sáng! Sẵn sàng làm việc hiệu quả chưa? Bạn có {pending} công việc đang chờ.", Category = "greeting", Priority = 10, IsActive = true },
            new() { Keywords = "good afternoon,chào buổi chiều,chiều tốt lành,buổi chiều,chào chiều", QuestionExample = "Good afternoon!", Response = "☀️ Chào buổi chiều! Hôm nay thế nào rồi? Còn {pending} công việc.", Category = "greeting", Priority = 10, IsActive = true },
            new() { Keywords = "good evening,chào buổi tối,tối tốt lành,buổi tối,chào tối", QuestionExample = "Good evening!", Response = "🌆 Chào buổi tối! Sắp kết thúc ngày rồi? Còn {pending} việc.", Category = "greeting", Priority = 10, IsActive = true },
            new() { Keywords = "good night,chúc ngủ ngon,ngủ ngon,đi ngủ,tối nay", QuestionExample = "Good night!", Response = "🌙 Chúc ngủ ngon! Nghỉ ngơi đi nhé, mai gặp lại!", Category = "greeting", Priority = 10, IsActive = true },
            new() { Keywords = "hello,hi,hey,xin chào,chào bạn,chào,ê,ơi,có ai không", QuestionExample = "Hello!", Response = "👋 Xin chào! Mình giúp gì được cho bạn? Đang theo dõi {pending} công việc cho bạn.", Category = "greeting", Priority = 5, IsActive = true },
            new() { Keywords = "bye,goodbye,tạm biệt,hẹn gặp lại,bai,bye bye,đi nhé,tạm", QuestionExample = "Goodbye!", Response = "👋 Tạm biệt! Chúc bạn một ngày tốt lành!", Category = "greeting", Priority = 5, IsActive = true },

            // ========== TASK COUNT QUESTIONS (Vietnamese & English) ==========
            new() { Keywords = "how many,bao nhiêu,số lượng,count,mấy việc,còn mấy,có bao nhiêu", QuestionExample = "How many tasks do I have?", Response = "📊 Bạn có {pending} công việc đang chờ và {overdue} đã quá hạn. Cố lên nhé!", Category = "task-count", Priority = 15, IsActive = true },
            new() { Keywords = "total tasks,tổng số,tổng công việc,tổng cộng,tất cả việc", QuestionExample = "What's my total task count?", Response = "📋 Tổng cộng: {pending} công việc đang chờ, {overdue} quá hạn. Cần chi tiết không?", Category = "task-count", Priority = 15, IsActive = true },

            // ========== TODAY'S WORK (Vietnamese & English) ==========
            new() { Keywords = "today,hôm nay,việc hôm nay,work today,do today,ngày hôm nay,làm gì hôm nay", QuestionExample = "What do I have today?", Response = "📋 Hôm nay bạn có {pending} công việc đang chờ. {overdue} đã quá hạn. Ưu tiên việc quá hạn trước nhé!", Category = "today", Priority = 20, IsActive = true },
            new() { Keywords = "what should i do,làm gì,tôi nên làm gì,where to start,bắt đầu từ đâu,nên làm gì,phải làm gì,làm cái gì", QuestionExample = "What should I do first?", Response = "🎯 Bắt đầu với việc khẩn cấp nhất! Bạn có {overdue} việc quá hạn cần chú ý. Từng bước một nhé!", Category = "today", Priority = 25, IsActive = true },
            new() { Keywords = "priority,ưu tiên,urgent,khẩn cấp,quan trọng,important,gấp,cần gấp", QuestionExample = "What's my priority?", Response = "🔥 Ưu tiên việc quá hạn trước ({overdue} việc). Sau đó làm việc còn lại ({pending} việc). Bạn làm được mà!", Category = "today", Priority = 25, IsActive = true },

            // ========== OVERDUE TASKS (Vietnamese & English) ==========
            new() { Keywords = "overdue,quá hạn,trễ hạn,late,deadline passed,hết hạn,trễ,muộn", QuestionExample = "Do I have any overdue tasks?", Response = "⚠️ Bạn có {overdue} việc quá hạn. Hãy ưu tiên hoàn thành những việc này sớm nhé!", Category = "overdue", Priority = 20, IsActive = true },
            new() { Keywords = "deadline,hạn chót,due date,ngày đến hạn,đến hạn,hạn cuối", QuestionExample = "Any upcoming deadlines?", Response = "📅 Kiểm tra danh sách công việc để xem deadline! Hiện có {overdue} việc đã quá hạn.", Category = "overdue", Priority = 20, IsActive = true },
            new() { Keywords = "missed,bỏ lỡ,forgot,quên,lỡ", QuestionExample = "Did I miss any tasks?", Response = "📋 Bạn có {overdue} việc quá hạn có thể đã bỏ lỡ. Xem lại danh sách để bắt kịp nhé!", Category = "overdue", Priority = 15, IsActive = true },

            // ========== PENDING TASKS (Vietnamese & English) ==========
            new() { Keywords = "pending,chưa hoàn thành,remaining,còn lại,left,chưa làm xong,đang chờ", QuestionExample = "What's pending?", Response = "📝 Còn {pending} việc đang chờ. Bạn đang tiến bộ đấy!", Category = "pending", Priority = 15, IsActive = true },
            new() { Keywords = "incomplete,chưa xong,not done,chưa làm,còn dở", QuestionExample = "What's incomplete?", Response = "📋 Còn {pending} việc chưa xong. Làm từng việc một nhé!", Category = "pending", Priority = 15, IsActive = true },

            // ========== STATUS & PROGRESS (Vietnamese & English) ==========
            new() { Keywords = "status,tình trạng,progress,tiến độ,how am i doing,làm việc thế nào,thế nào rồi,sao rồi", QuestionExample = "What's my status?", Response = "📈 Tình trạng: {pending} việc đang chờ, {overdue} quá hạn. Tiếp tục cố gắng nhé!", Category = "status", Priority = 20, IsActive = true },
            new() { Keywords = "report,báo cáo,summary,tóm tắt,overview,tổng quan,tổng kết", QuestionExample = "Give me a summary", Response = "📊 Tóm tắt: {pending} đang chờ | {overdue} quá hạn | Giờ: {time}. Bạn làm tốt lắm!", Category = "status", Priority = 20, IsActive = true },
            new() { Keywords = "productivity,năng suất,efficiency,hiệu quả,làm việc tốt không", QuestionExample = "How's my productivity?", Response = "📈 Bạn có {pending} việc đang chờ và {overdue} quá hạn. Hoàn thành thêm việc để tăng năng suất!", Category = "status", Priority = 15, IsActive = true },

            // ========== MOTIVATION (Vietnamese & English) ==========
            new() { Keywords = "motivate,động viên,encourage,khích lệ,inspire,cảm hứng,cổ vũ", QuestionExample = "I need motivation", Response = "💪 Bạn làm được mà! {pending} việc có vẻ nhiều, nhưng làm từng cái một nhé. Cố lên!", Category = "motivation", Priority = 10, IsActive = true },
            new() { Keywords = "tired,mệt,exhausted,kiệt sức,burnout,stress,căng thẳng,mệt quá,mệt mỏi", QuestionExample = "I'm tired", Response = "🌟 Nghỉ ngơi một chút cũng được! Uống nước, thư giãn, rồi quay lại khỏe hơn. {pending} việc vẫn ở đây.", Category = "motivation", Priority = 15, IsActive = true },
            new() { Keywords = "lazy,lười,procrastinating,trì hoãn,can't focus,không tập trung,lười biếng,không muốn làm", QuestionExample = "I'm feeling lazy", Response = "🎯 Bắt đầu với việc nhỏ nhất! Chỉ cần 5 phút - bạn sẽ ngạc nhiên mình làm được nhiều như nào!", Category = "motivation", Priority = 15, IsActive = true },
            new() { Keywords = "give up,bỏ cuộc,hopeless,tuyệt vọng,overwhelmed,quá tải,muốn bỏ,không làm được", QuestionExample = "I want to give up", Response = "🤗 Đừng bỏ cuộc! Ai cũng từng là người mới bắt đầu. {pending} việc có vẻ nhiều, nhưng bạn đã vượt qua khó khăn trước đây!", Category = "motivation", Priority = 20, IsActive = true },
            new() { Keywords = "success,thành công,achieve,đạt được,accomplish,hoàn thành xuất sắc,làm xong,xong hết", QuestionExample = "I completed all tasks!", Response = "🎉 Chúc mừng! Bạn làm tốt lắm! Tiếp tục phát huy nhé!", Category = "motivation", Priority = 10, IsActive = true },

            // ========== TIME (Vietnamese & English) ==========
            new() { Keywords = "what time,mấy giờ,time now,giờ hiện tại,current time,bây giờ mấy giờ", QuestionExample = "What time is it?", Response = "🕐 Bây giờ là {time}. Làm việc hiệu quả nào!", Category = "time", Priority = 15, IsActive = true },
            new() { Keywords = "when,khi nào,schedule,lịch trình,lúc nào", QuestionExample = "When should I work?", Response = "⏰ Bây giờ là {time}. Kiểm tra deadline và lên kế hoạch nhé!", Category = "time", Priority = 10, IsActive = true },

            // ========== HELP & ABOUT (Vietnamese & English) ==========
            new() { Keywords = "help,giúp,hướng dẫn,guide,assist,hỗ trợ,trợ giúp,giúp đỡ,cứu", QuestionExample = "Can you help me?", Response = "💡 Mình có thể giúp: theo dõi công việc, deadline, tiến độ, và động viên. Thử hỏi: 'Hôm nay làm gì?' hoặc 'Có bao nhiêu việc?'", Category = "help", Priority = 15, IsActive = true },
            new() { Keywords = "what can you do,bạn làm được gì,features,tính năng,capabilities,khả năng,làm được gì", QuestionExample = "What can you do?", Response = "🤖 Mình có thể: theo dõi công việc, hiện deadline, cập nhật tiến độ, nhắc nhở, và động viên bạn! Hỏi mình bất cứ gì về công việc!", Category = "help", Priority = 20, IsActive = true },
            new() { Keywords = "who are you,bạn là ai,your name,tên bạn,introduce,giới thiệu,mày là ai", QuestionExample = "Who are you?", Response = "🤖 Mình là AI Companion của bạn! Mình giúp quản lý công việc, theo dõi deadline, và giữ năng suất. Đang theo dõi {pending} việc cho bạn!", Category = "help", Priority = 15, IsActive = true },
            new() { Keywords = "how to use,cách sử dụng,tutorial,hướng dẫn sử dụng,dùng thế nào,sử dụng như nào", QuestionExample = "How do I use you?", Response = "📖 Chat với mình thôi! Hỏi về công việc, deadline, hoặc tiến độ. Thử: 'Mình nên làm gì?' hoặc 'Cho xem tiến độ'. Mình hiểu cả tiếng Anh và tiếng Việt!", Category = "help", Priority = 20, IsActive = true },

            // ========== THANKS (Vietnamese & English) ==========
            new() { Keywords = "thank,cảm ơn,thanks,cám ơn,appreciate,trân trọng,tks,thankiu", QuestionExample = "Thank you!", Response = "😊 Không có gì! Vui lòng giúp được bạn. Cố gắng hoàn thành {pending} việc nhé!", Category = "thanks", Priority = 10, IsActive = true },
            new() { Keywords = "great job,làm tốt lắm,awesome,tuyệt vời,good work,giỏi lắm,hay lắm,ok lắm", QuestionExample = "Great job!", Response = "🌟 Cảm ơn bạn! Bạn mới là người làm việc chăm chỉ. Còn {pending} việc nữa!", Category = "thanks", Priority = 10, IsActive = true },

            // ========== VIETNAMESE SPECIFIC (Enhanced) ==========
            new() { Keywords = "có việc gì,việc gì,cần làm gì,làm cái gì đây,có gì không", QuestionExample = "Có việc gì không?", Response = "📋 Bạn có {pending} công việc đang chờ và {overdue} công việc quá hạn. Hãy bắt đầu nào!", Category = "vietnamese", Priority = 25, IsActive = true },
            new() { Keywords = "công việc,task,nhiệm vụ,việc,danh sách việc", QuestionExample = "Cho xem công việc", Response = "📝 Hiện có {pending} công việc cần hoàn thành. {overdue} đã quá hạn. Cố lên!", Category = "vietnamese", Priority = 15, IsActive = true },
            new() { Keywords = "nhắc nhở,reminder,đừng quên,nhắc tôi,nhắc mình", QuestionExample = "Nhắc nhở tôi", Response = "🔔 Nhắc bạn: {pending} việc đang chờ, {overdue} đã quá hạn! Đừng trì hoãn nhé!", Category = "vietnamese", Priority = 15, IsActive = true },
            new() { Keywords = "hoàn thành,xong,done,completed,finish,làm xong rồi,xong rồi", QuestionExample = "Tôi đã hoàn thành!", Response = "🎉 Tuyệt vời! Tiếp tục phát huy nhé! Còn {pending} việc cần làm.", Category = "vietnamese", Priority = 15, IsActive = true },
            // Additional Vietnamese conversational phrases
            new() { Keywords = "alo,à lô,nghe không,có ở đó không,có nghe không", QuestionExample = "Alo?", Response = "👋 Mình đây! Mình giúp gì được cho bạn?", Category = "vietnamese", Priority = 20, IsActive = true },
            new() { Keywords = "ok,được rồi,ừ,ừm,oke,okie,được", QuestionExample = "OK", Response = "👍 Được rồi! Có gì cần mình giúp thêm không?", Category = "vietnamese", Priority = 5, IsActive = true },
            new() { Keywords = "không hiểu,nói gì,ý là gì,nghĩa là gì,sao ý", QuestionExample = "Không hiểu?", Response = "🤔 Xin lỗi nếu mình chưa rõ ràng! Bạn muốn hỏi về công việc, deadline, hay tiến độ?", Category = "vietnamese", Priority = 20, IsActive = true },
            new() { Keywords = "test,thử,kiểm tra,test thử", QuestionExample = "Test thử", Response = "✅ Mình hoạt động bình thường! Bạn có {pending} việc đang chờ. Cần gì cứ hỏi nhé!", Category = "vietnamese", Priority = 10, IsActive = true },
            new() { Keywords = "yêu,thương,cute,dễ thương,đáng yêu", QuestionExample = "Yêu bạn!", Response = "💕 Mình cũng yêu bạn! Cố gắng hoàn thành {pending} việc nhé, mình luôn ở đây hỗ trợ!", Category = "vietnamese", Priority = 5, IsActive = true },
            new() { Keywords = "ghét,chán,bực,khó chịu,tức", QuestionExample = "Ghét quá!", Response = "😅 Mình hiểu cảm giác đó! Thư giãn một chút rồi làm tiếp nhé. {pending} việc vẫn đợi bạn.", Category = "vietnamese", Priority = 10, IsActive = true },

            // ========== SPECIFIC QUERIES (Vietnamese & English) ==========
            new() { Keywords = "urgent task,việc gấp,khẩn cấp,emergency,cần gấp,việc khẩn", QuestionExample = "Any urgent tasks?", Response = "🚨 {overdue} việc quá hạn cần xử lý ngay! Kiểm tra danh sách và ưu tiên nhé.", Category = "specific", Priority = 25, IsActive = true },
            new() { Keywords = "clear,xóa,reset,làm mới,dọn dẹp", QuestionExample = "Clear completed tasks", Response = "🧹 Để xóa việc đã hoàn thành, dùng panel quản lý công việc. Mình ở đây giúp bạn sắp xếp!", Category = "specific", Priority = 10, IsActive = true },
            new() { Keywords = "add task,thêm việc,new task,tạo việc,create task,thêm công việc", QuestionExample = "Add a new task", Response = "➕ Để thêm việc mới, nhấn nút + hoặc dùng panel nhập công việc. Mình sẽ theo dõi cho bạn!", Category = "specific", Priority = 15, IsActive = true }
        };
    }
}
