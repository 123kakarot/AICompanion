# AICompanion Zalo Integration - User Manual

The Zalo Integration enables two-way messaging with your AI companion via Zalo Official Account (OA).

---

## Overview

| Component | Purpose |
|-----------|---------|
| **Webhook Service** | Receives messages from Zalo |
| **Zalo API Client** | Sends responses to users |
| **Message Queue** | Processes messages reliably |

**Benefits:**
- Chat with AI from your phone
- Create tasks via natural language
- Receive proactive reminders
- Two-way conversation

---

## Prerequisites

### 1. Zalo OA Account

1. Go to https://oa.zalo.me
2. Create an Official Account
3. Complete verification (requires business registration)

### 2. Zalo Developer App

1. Go to https://developers.zalo.me
2. Create a new app
3. Link to your OA
4. Note your credentials:
   - App ID
   - OA Secret Key
   - Refresh Token

### 3. Public Webhook URL

Your webhook must be accessible from the internet:
- Production: Use your domain (e.g., `https://api.yoursite.com/webhook/zalo`)
- Development: Use ngrok or similar tunnel

---

## Quick Start

### Step 1: Configure Credentials

Edit `src/AICompanion.Webhook/appsettings.json`:

```json
{
  "Zalo": {
    "AppId": "1234567890",
    "OASecretKey": "your-oa-secret-key-here",
    "RefreshToken": "your-refresh-token-here"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=aicompanion;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

### Step 2: Start Webhook Service

```bash
cd src/AICompanion.Webhook
dotnet run
```

Service starts at: `http://localhost:5000`

### Step 3: Expose to Internet (Development)

```bash
# Install ngrok
choco install ngrok

# Start tunnel
ngrok http 5000
```

Copy the HTTPS URL (e.g., `https://abc123.ngrok.io`)

### Step 4: Configure Zalo Webhook

1. Go to Zalo Developer Console
2. Navigate to your app settings
3. Set webhook URL: `https://abc123.ngrok.io/webhook/zalo`
4. Save and verify

### Step 5: Test

Send a message to your OA via Zalo app. You should receive an AI response.

---

## Configuration Reference

### Zalo Settings

```json
{
  "Zalo": {
    "AppId": "string",
    "OASecretKey": "string",
    "RefreshToken": "string",
    "TokenEndpoint": "https://oauth.zaloapp.com/v4/oa/access_token",
    "ApiEndpoint": "https://openapi.zalo.me/v3.0/oa"
  }
}
```

| Parameter | Description | Required |
|-----------|-------------|----------|
| `AppId` | Zalo App ID from developer console | Yes |
| `OASecretKey` | OA Secret Key for signature verification | Yes |
| `RefreshToken` | Token to get access tokens | Yes |
| `TokenEndpoint` | OAuth token endpoint | No (default provided) |
| `ApiEndpoint` | Zalo API base URL | No (default provided) |

### Companion Settings

```json
{
  "Companion": {
    "AntiSpamMinutes": 5,
    "QuietStart": "22:00",
    "QuietEnd": "07:00"
  }
}
```

| Parameter | Description | Default |
|-----------|-------------|---------|
| `AntiSpamMinutes` | Min interval between proactive messages | 5 |
| `QuietStart` | Start of quiet hours (no outbound) | 22:00 |
| `QuietEnd` | End of quiet hours | 07:00 |

---

## Webhook Endpoints

### POST /webhook/zalo

Receives events from Zalo.

**Request Headers:**
| Header | Description |
|--------|-------------|
| `X-ZEvent-Signature` | HMAC signature for verification |
| `Content-Type` | `application/json` |

**Supported Events:**

| Event Name | Description |
|------------|-------------|
| `user_send_text` | User sends text message |
| `user_send_image` | User sends image |
| `user_send_file` | User sends file |
| `user_send_sticker` | User sends sticker |
| `follow` | User follows OA |
| `unfollow` | User unfollows OA |

**Example Payload (user_send_text):**
```json
{
  "app_id": "1234567890",
  "event_name": "user_send_text",
  "timestamp": "1702992000000",
  "sender": {
    "id": "user_zalo_id"
  },
  "recipient": {
    "id": "oa_id"
  },
  "message": {
    "msg_id": "message_id",
    "text": "Hello, I need help with my tasks"
  }
}
```

**Response:**
```json
{
  "error": 0,
  "message": "success"
}
```

### GET /health

Health check endpoint.

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2025-12-19T10:30:00Z",
  "services": {
    "database": "connected",
    "zalo": "configured"
  }
}
```

---

## Message Flow

```
┌──────────┐     ┌──────────┐     ┌──────────────┐     ┌──────────┐
│  User    │────>│  Zalo    │────>│   Webhook    │────>│ AI Brain │
│ (Phone)  │     │ Server   │     │   Service    │     │          │
└──────────┘     └──────────┘     └──────────────┘     └──────────┘
     ^                                   │                    │
     │                                   │                    │
     │           ┌──────────┐            │                    │
     └───────────│  Zalo    │<───────────┴────────────────────┘
                 │   API    │
                 └──────────┘
```

1. User sends message via Zalo app
2. Zalo server forwards to your webhook
3. Webhook validates signature
4. Message processed by AI brain
5. Response sent via Zalo API
6. User receives response in Zalo

---

## Sending Messages

### Text Message

```csharp
// Internal service usage
await _zaloService.SendTextMessageAsync(userId, "Hello! How can I help?");
```

**API Call (internal):**
```http
POST https://openapi.zalo.me/v3.0/oa/message/cs
Authorization: Bearer {access_token}
Content-Type: application/json

{
  "recipient": {
    "user_id": "user_zalo_id"
  },
  "message": {
    "text": "Hello! How can I help?"
  }
}
```

### Message with Buttons

```csharp
var buttons = new List<ZaloButton>
{
    new("View Tasks", "postback", "view_tasks"),
    new("Add Task", "postback", "add_task")
};

await _zaloService.SendButtonMessageAsync(userId, "What would you like to do?", buttons);
```

---

## Handling Events

### User Sends Text

The webhook automatically:
1. Extracts message text
2. Looks up or creates user
3. Sends to AI for processing
4. Queues response

**Example user messages:**
```
"What tasks do I have today?"
"Remind me to call John tomorrow"
"Help me understand async/await"
```

### User Follows OA

When a user follows:
1. User record created in database
2. Welcome message sent
3. Initial status set to "Active"

**Welcome message example:**
```
Hello! I'm your AI Companion.

I can help you with:
- Managing your tasks
- Answering programming questions
- Providing reminders

Just send me a message to get started!
```

### User Unfollows OA

When a user unfollows:
1. User marked as inactive
2. No more messages sent
3. Data retained (can be purged)

---

## Token Management

### Access Token Refresh

Access tokens expire after a period. The service automatically:

1. Checks token validity before API calls
2. Refreshes using refresh token when expired
3. Stores new access token

**Manual refresh:**
```bash
curl -X POST https://oauth.zaloapp.com/v4/oa/access_token \
  -d "refresh_token=YOUR_REFRESH_TOKEN" \
  -d "app_id=YOUR_APP_ID" \
  -d "grant_type=refresh_token"
```

### Refresh Token Rotation

Zalo may rotate refresh tokens. When this happens:
1. Update `RefreshToken` in appsettings.json
2. Restart webhook service

---

## Proactive Messaging

### Daily Check-in

At wake time, the companion sends:
```
Good morning! Here's your task summary:

- 3 pending tasks
- 1 due today: "Submit report"
- 2 overdue

Would you like details?
```

### Overdue Reminders

When tasks become overdue:
```
Reminder: "Submit report" is now overdue!

Would you like to:
1. Mark as complete
2. Reschedule
3. Delete task
```

### Quiet Hours

During quiet hours (default 22:00-07:00):
- No proactive messages sent
- Incoming messages still processed
- Responses queued for morning

---

## Error Handling

### Signature Verification Failed

**Symptom:** Webhook returns 403

**Solution:**
1. Verify `OASecretKey` matches Zalo console
2. Check request body not modified in transit
3. Ensure UTF-8 encoding

### Token Expired

**Symptom:** API calls return 401

**Solution:**
1. Service auto-refreshes tokens
2. If persistent, check refresh token validity
3. Generate new refresh token from Zalo console

### Rate Limiting

**Symptom:** API calls return 429

**Solution:**
1. Reduce message frequency
2. Implement backoff strategy
3. Check Zalo rate limits in console

### Message Not Delivered

**Symptom:** User doesn't receive response

**Solutions:**
1. Check webhook logs for errors
2. Verify user hasn't unfollowed
3. Check message content (no banned words)
4. Verify access token valid

---

## Security Best Practices

### 1. Verify Signatures

Always verify webhook signatures:
```csharp
bool isValid = VerifySignature(requestBody, signature, secretKey);
if (!isValid) return Unauthorized();
```

### 2. Store Credentials Securely

Never commit credentials to source control:
```bash
# Use environment variables
export ZALO_OA_SECRET_KEY="your-secret"

# Or user secrets (development)
dotnet user-secrets set "Zalo:OASecretKey" "your-secret"
```

### 3. Use HTTPS

Always use HTTPS for webhook URL:
- Required by Zalo
- Prevents man-in-the-middle attacks
- Protects user data

### 4. Validate User Input

Sanitize all user messages before processing:
```csharp
var sanitized = SanitizeInput(message.Text);
```

---

## Development Setup

### Using ngrok

```bash
# Start webhook service
dotnet run --project src/AICompanion.Webhook

# In another terminal, start ngrok
ngrok http 5000

# Note the HTTPS URL
# Example: https://abc123.ngrok.io
```

### Configure Zalo Console

1. Go to https://developers.zalo.me
2. Select your app
3. Navigate to Webhook settings
4. Enter ngrok URL: `https://abc123.ngrok.io/webhook/zalo`
5. Click Verify

### Testing Messages

```bash
# Send test message (requires curl with JSON support)
curl -X POST http://localhost:5000/webhook/zalo \
  -H "Content-Type: application/json" \
  -H "X-ZEvent-Signature: test" \
  -d '{
    "event_name": "user_send_text",
    "sender": {"id": "test_user"},
    "message": {"text": "Hello"}
  }'
```

---

## Production Deployment

### Checklist

- [ ] HTTPS certificate configured
- [ ] Production database connection
- [ ] Credentials in secure storage (not appsettings)
- [ ] Logging configured
- [ ] Health monitoring enabled
- [ ] Backup strategy for user data

### Environment Variables

```bash
# Production environment
export ASPNETCORE_ENVIRONMENT=Production
export ZALO_APP_ID=your_app_id
export ZALO_OA_SECRET_KEY=your_secret
export ZALO_REFRESH_TOKEN=your_token
export ConnectionStrings__DefaultConnection="Host=prod-db;..."
```

### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY publish/ .
EXPOSE 80
ENTRYPOINT ["dotnet", "AICompanion.Webhook.dll"]
```

---

## Troubleshooting

### Webhook Not Receiving Events

1. **Check Zalo console** - Is webhook URL correctly configured?
2. **Check tunnel** - Is ngrok running? Has URL changed?
3. **Check logs** - Any errors in webhook startup?
4. **Verify endpoint** - Can you access `/health` endpoint?

### Messages Not Sending

1. **Check access token** - Is it valid?
2. **Check user status** - Has user unfollowed?
3. **Check rate limits** - Too many messages?
4. **Check content** - Any banned words?

### High Latency

1. **Check AI response time** - Claude API slow?
2. **Check database** - Connection pool issues?
3. **Check network** - DNS resolution?
4. **Check queue** - Messages backing up?

### Memory Leaks

1. **Check connections** - Are HTTP clients disposed?
2. **Check subscriptions** - Are event handlers cleaned up?
3. **Restart service** - Temporary fix
4. **Profile application** - Find root cause

---

## Logging

### Log Locations

```
logs/webhook-YYYYMMDD.log
```

### Log Levels

| Level | Description |
|-------|-------------|
| Information | Normal operations |
| Warning | Potential issues |
| Error | Failures |
| Debug | Detailed debugging |

### Example Log Entries

```
[INF] Received webhook event: user_send_text from user_123
[INF] Processing message: "What tasks do I have?"
[INF] Generated response: "You have 3 pending tasks..."
[INF] Sent response to user_123
```

---

## API Reference

### Zalo API Endpoints Used

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/v4/oa/access_token` | POST | Refresh access token |
| `/v3.0/oa/message/cs` | POST | Send customer service message |
| `/v3.0/oa/user/detail` | GET | Get user details |

### Rate Limits

| Operation | Limit |
|-----------|-------|
| Messages per minute | 100 |
| API calls per day | 10,000 |
| Messages per conversation | Varies |

Refer to Zalo documentation for current limits.
