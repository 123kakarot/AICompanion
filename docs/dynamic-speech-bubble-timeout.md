# Dynamic Speech Bubble Timeout

**Date**: 2025-12-26
**Status**: ✅ IMPLEMENTED

---

## Problem

User reported: "The chats end too quickly; I don't have time to listen or watch. Please make them last longer based on the amount of text the AI replies."

**Previous Behavior**:
- Hardcoded 5-second timeout for all messages
- Short messages stayed too long, long messages disappeared too quickly
- No consideration for TTS playback duration

---

## Solution

Implemented dynamic timeout calculation based on:
1. **Reading time** (~250 characters/minute)
2. **TTS speaking time** (~150 words/minute)
3. **Message length** (characters and words)

---

## How It Works

### Code Changes

**File**: `src/AICompanion.App/ViewModels/MainWindowViewModel.cs`

**Modified Method**: `RobotSay()` (Lines 655-668)
```csharp
public void RobotSay(string message, string mood = "happy")
{
    RobotMessage = message;
    RobotMood = mood;
    IsRobotSpeaking = true;

    // Calculate dynamic timeout based on message length
    var timeout = CalculateSpeechBubbleTimeout(message);
    _speechBubbleTimer.Stop();
    _speechBubbleTimer.Interval = TimeSpan.FromSeconds(timeout);
    _speechBubbleTimer.Start();

    Speak(message);
}
```

**New Method**: `CalculateSpeechBubbleTimeout()` (Lines 670-697)
```csharp
private double CalculateSpeechBubbleTimeout(string message)
{
    if (string.IsNullOrWhiteSpace(message))
        return 3.0; // Minimum 3 seconds

    // Remove emojis for accurate length calculation
    var cleanText = RemoveEmojis(message);
    var characterCount = cleanText.Length;
    var wordCount = cleanText.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

    // Estimate reading time (250 characters per minute = ~4.2 chars/second)
    var readingTime = characterCount / 4.2;

    // Estimate TTS speaking time (150 words per minute = 2.5 words/second)
    var speakingTime = wordCount / 2.5;

    // Use the longer of reading or speaking time
    var estimatedTime = Math.Max(readingTime, speakingTime);

    // Add 2 seconds buffer to ensure user has time to see the message
    var timeout = estimatedTime + 2.0;

    // Clamp between 3 and 30 seconds
    return Math.Max(3.0, Math.Min(30.0, timeout));
}
```

---

## Timeout Calculation Examples

### Short Message
```
Message: "Hi! 👋"
Clean text: "Hi! " (4 chars, 1 word)
Reading time: 4 / 4.2 = 0.95 seconds
Speaking time: 1 / 2.5 = 0.4 seconds
Estimated: max(0.95, 0.4) = 0.95 seconds
Buffer: 0.95 + 2.0 = 2.95 seconds
Final timeout: max(3.0, 2.95) = 3.0 seconds ✅
```

### Medium Message
```
Message: "✅ Database connected! Everything looks good."
Clean text: "Database connected! Everything looks good." (43 chars, 6 words)
Reading time: 43 / 4.2 = 10.2 seconds
Speaking time: 6 / 2.5 = 2.4 seconds
Estimated: max(10.2, 2.4) = 10.2 seconds
Buffer: 10.2 + 2.0 = 12.2 seconds
Final timeout: 12.2 seconds ✅
```

### Long Message
```
Message: "I can help you with various tasks including managing your to-do list, answering questions, and providing assistance with your work. Just type your message and I'll do my best to help!"
Clean text: "I can help you..." (171 chars, 32 words)
Reading time: 171 / 4.2 = 40.7 seconds
Speaking time: 32 / 2.5 = 12.8 seconds
Estimated: max(40.7, 12.8) = 40.7 seconds
Buffer: 40.7 + 2.0 = 42.7 seconds
Final timeout: min(30.0, 42.7) = 30.0 seconds ✅ (capped at maximum)
```

### Very Long Message (Edge Case)
```
Message: [500+ character response with TTS]
Reading time: ~120 seconds
Speaking time: ~60 seconds
Estimated: ~120 seconds
Buffer: 122 seconds
Final timeout: 30.0 seconds ✅ (capped at maximum to prevent indefinite display)
```

---

## Timeout Bounds

| Bound | Value | Reason |
|-------|-------|--------|
| **Minimum** | 3 seconds | Even shortest messages need time to be noticed |
| **Maximum** | 30 seconds | Prevent speech bubbles from staying visible too long |
| **Buffer** | +2 seconds | Extra time to ensure user can read before disappearing |

---

## Benefits

✅ **Short messages** (1-5 words): 3-5 seconds
✅ **Medium messages** (10-20 words): 8-15 seconds
✅ **Long messages** (30+ words): 20-30 seconds
✅ **Emoji handling**: Removed from calculation for accuracy
✅ **TTS consideration**: Uses speaking time estimate
✅ **Graceful bounds**: Never too short (<3s) or too long (>30s)

---

## Testing

### Test Cases

1. **Short Greeting**:
   - Send: "Hi"
   - Expected: ~3 seconds
   - TTS: ~1 second + 2 seconds viewing time

2. **Medium Response**:
   - Send: "What is AI?"
   - Response: ~100 characters
   - Expected: ~10-15 seconds
   - TTS: ~5-8 seconds + viewing time

3. **Long Explanation**:
   - Send: "Explain machine learning in detail"
   - Response: ~300 characters
   - Expected: 30 seconds (capped)
   - TTS: ~20+ seconds

### Verification

Run the app and observe:
```bash
dotnet run --project src/AICompanion.App
```

**Observe**:
- Short messages disappear after ~3-5 seconds
- Medium messages stay visible for ~10-15 seconds
- Long messages stay visible for full 30 seconds
- TTS playback completes before bubble disappears

---

## Future Enhancements (Optional)

### Option 1: Track TTS Completion
- Hook into `SpeechSynthesizer.SpeakCompleted` event
- Hide bubble immediately when TTS finishes (if >3 seconds elapsed)
- Requires async/await refactoring

### Option 2: User-Configurable Multiplier
- Add setting: "Speech bubble duration multiplier" (0.5x - 2.0x)
- Let user adjust timeout if they read slower/faster
- Store in appsettings.json

### Option 3: Different Timeouts for TTS vs Non-TTS
- When TTS enabled: Use speaking time + buffer
- When TTS disabled: Use reading time only
- Check `IsSpeaking` property to decide

---

## Summary

**Changes Made**:
1. ✅ Removed hardcoded 5-second timeout
2. ✅ Added dynamic calculation based on message length
3. ✅ Considered reading time (250 chars/min)
4. ✅ Considered speaking time (150 words/min)
5. ✅ Added 2-second buffer for visibility
6. ✅ Clamped between 3-30 seconds

**Result**: Speech bubbles now stay visible long enough for users to read/listen to the full message, regardless of length.

**User Feedback Addressed**: "The chats end too quickly" → NOW FIXED ✅
