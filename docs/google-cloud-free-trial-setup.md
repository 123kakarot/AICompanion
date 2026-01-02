# Google Cloud Free Trial - $300 Credit Setup

## Overview

**Free Trial Offer**:
- **$300 credit** for 90 days
- Full paid tier limits
- No automatic charges after trial
- Perfect for testing AICompanion app!

## Quick Setup (10 Minutes)

### Step 1: Activate Free Trial

1. Go to: https://console.cloud.google.com/freetrial
2. Click **"Start free trial"** or **"Activate"**
3. Sign in with Google account
4. Enter payment details (for verification only - won't be charged)
5. Accept terms
6. Get **$300 credit** automatically added

### Step 2: Create Project

1. In Cloud Console, click **"Select a project"**
2. Click **"New Project"**
3. Name: `AICompanion-App`
4. Click **"Create"**
5. Wait ~30 seconds for project creation

### Step 3: Enable Gemini API

1. Go to: https://console.cloud.google.com/apis/library
2. Search: **"Generative Language API"**
3. Click on it
4. Click **"Enable"**
5. Wait 1-2 minutes

### Step 4: Create API Key

1. Go to: https://aistudio.google.com/app/apikey
2. Click **"Create API Key"**
3. Select your project: **AICompanion-App**
4. Copy the API key

### Step 5: Update Your App

Edit `src/AICompanion.App/appsettings.json`:

```json
{
  "Gemini": {
    "ApiKey": "AIza...YOUR_NEW_KEY_HERE",
    "Model": "gemini-2.0-flash"
  }
}
```

### Step 6: Test It

```bash
dotnet run --project src/AICompanion.App
```

Send a message - should work with no quota issues!

---

## Monitor Your Credit

**Dashboard**: https://console.cloud.google.com/billing/reports

**Check**:
- Credit remaining
- Daily spending
- Projected usage

**Set Alert** (Optional but recommended):

1. Go to: https://console.cloud.google.com/billing/budgets
2. Create budget: $10/month
3. Set alerts at 50%, 90%, 100%
4. Add email notification

---

## Expected Usage

**Light User** (100 messages/day):
```
Daily: $0.008
90 days: $0.72 total
Credit used: 0.24%
```

**Normal User** (500 messages/day):
```
Daily: $0.04
90 days: $3.60 total
Credit used: 1.2%
```

**Heavy User** (1,000 messages/day):
```
Daily: $0.08
90 days: $7.20 total
Credit used: 2.4%
```

**Even with HEAVY usage, you'll use <3% of your $300 credit!**

---

## After 90 Days

### Option 1: Continue with Paid Tier
- Cost: $1-2/month (very cheap)
- Keep high limits
- No interruption

### Option 2: Downgrade to Free Tier
- 0 cost
- Back to 1,500 requests/day
- Still enough for normal usage with caching

### Option 3: Get Another Free Trial
- Use different Google account
- Another $300 credit
- Another 90 days free

**Note**: No automatic charges - you choose!

---

## Benefits Summary

✅ **$300 free credit** for 90 days
✅ **Paid tier limits** (1,000 RPM, 10,000 RPD)
✅ **No quota issues** for 3 months
✅ **No automatic billing** after trial
✅ **Only use ~$3-7** of the $300 credit
✅ **Perfect for testing** your app

---

## Support & Resources

- **Free Trial FAQ**: https://cloud.google.com/free/docs/gcp-free-tier
- **Billing Dashboard**: https://console.cloud.google.com/billing
- **Usage Reports**: https://console.cloud.google.com/billing/reports
- **Support**: https://cloud.google.com/support

---

## Troubleshooting

**Issue**: "Free trial not available"
- **Fix**: Use different Google account OR already used trial before

**Issue**: "Payment verification failed"
- **Fix**: Use valid credit/debit card (won't be charged)

**Issue**: "API key not working"
- **Fix**: Wait 2-3 minutes after enabling API, then try again

**Issue**: "Still hitting quota limits"
- **Fix**: Make sure API key is from Cloud project (not AI Studio project)

---

## Quick Checklist

- [ ] Activate free trial ($300 credit)
- [ ] Create Cloud project
- [ ] Enable Generative Language API
- [ ] Create API key (paid tier)
- [ ] Update appsettings.json
- [ ] Set budget alert ($10/month)
- [ ] Test with message
- [ ] Bookmark billing dashboard

**Setup time**: ~10 minutes
**Cost**: $0 for 90 days!
**Value**: Priceless! 🎉
