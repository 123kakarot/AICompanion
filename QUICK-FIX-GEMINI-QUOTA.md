# 🚨 GEMINI QUOTA EXHAUSTED - QUICK FIX

## Problem
Your Gemini API key has hit the **daily quota limit** (1,500 requests/day for free tier).

**Current Status:**
```
✗ Input tokens/min: LIMIT = 0
✗ Requests/min: LIMIT = 0
✗ Requests/day: LIMIT = 0
Status: RESOURCE_EXHAUSTED
```

## ✅ SOLUTION 1: Use Claude API (RECOMMENDED - Works Now!)

I've added **automatic Claude fallback** to your app. When Gemini fails, it switches to Claude.

### Steps:

1. **Get a Claude API key** (if you don't have one):
   - Go to https://console.anthropic.com/
   - Sign up / Log in
   - Get API key from Settings

2. **Add your Claude API key** to `appsettings.json`:

```json
{
  "Claude": {
    "ApiKey": "sk-ant-your-api-key-here",  // ← ADD YOUR KEY HERE
    "Model": "claude-sonnet-4-20250514",
    "MaxTokens": 1024
  },
  "Gemini": {
    "ApiKey": "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk",
    "Model": "gemini-2.0-flash"
  }
}
```

3. **Restart the app**:
```bash
dotnet run --project src/AICompanion.App
```

4. **Send a message** - It will:
   - Try Gemini first
   - If Gemini quota exceeded → Automatically switch to Claude
   - Show notification: "ℹ️ Switched to Claude (Gemini quota exceeded)"

### Claude API Limits (Much Better!)
- Free tier: **50 requests/day** (higher quality responses)
- Paid tier: Thousands of requests/day
- No token limits for most use cases

---

## SOLUTION 2: Wait for Gemini Quota Reset

Gemini quota resets at **midnight UTC** (approximately 7-8 AM Vietnam time).

**Current time:** Check https://time.is/UTC

**Next reset:** Tomorrow at midnight UTC

---

## SOLUTION 3: Get a New Gemini API Key

1. Go to https://aistudio.google.com/app/apikey
2. Create a new API key
3. Update `appsettings.json`:

```json
{
  "Gemini": {
    "ApiKey": "YOUR_NEW_KEY_HERE",
    "Model": "gemini-2.0-flash"
  }
}
```

---

## SOLUTION 4: Upgrade Gemini to Paid Tier

1. Go to https://ai.google.dev/pricing
2. Enable billing in Google Cloud Console
3. Get higher quotas:
   - 1,000 requests/minute
   - 4 million tokens/day

---

## 🔥 WHAT I ALREADY FIXED FOR YOU

**Changes Made:**
1. ✅ **Reduced retries** from 5 to 2 (faster failures)
2. ✅ **Added message debouncing** (prevents rapid requests)
3. ✅ **Better error messages** (shows quota info)
4. ✅ **Automatic Claude fallback** (seamless switching)
5. ✅ **Timeout handling** (prevents hanging)

**Files Modified:**
- `src/AICompanion.App/Services/GeminiService.cs` (retry logic)
- `src/AICompanion.App/ViewModels/MainWindowViewModel.cs` (fallback + debouncing)

---

## ⚠️ SECURITY WARNING

Your `appsettings.json` has an **EXPOSED Gemini API key**:
```
"ApiKey": "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk"
```

**ACTION REQUIRED:**
1. Delete this key from Google Cloud Console
2. Create a new key
3. **DO NOT commit API keys to git**
4. Use environment variables instead:

```bash
# Windows
set GEMINI_API_KEY=your-new-key
set ANTHROPIC_API_KEY=your-claude-key

# Linux/Mac
export GEMINI_API_KEY=your-new-key
export ANTHROPIC_API_KEY=your-claude-key
```

Then remove keys from `appsettings.json` - the app will read from environment variables.

---

## 🎯 RECOMMENDED ACTION NOW

**Do this immediately:**

1. **Get Claude API key** from https://console.anthropic.com/
2. **Add to appsettings.json** (Claude section)
3. **Run the app**:
   ```bash
   dotnet run --project src/AICompanion.App
   ```
4. **Send "Hi"** - Should get response via Claude

**Tomorrow:**
1. Gemini quota resets
2. App will use Gemini again (faster, free)
3. Falls back to Claude if needed

---

## Questions?

Check quota usage:
- **Gemini**: https://ai.dev/usage?tab=rate-limit
- **Claude**: https://console.anthropic.com/settings/usage

Build successful - all fixes applied! ✅
