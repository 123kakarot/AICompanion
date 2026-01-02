# AICompanion Real-Time (SignalR) - User Manual

The SignalR hubs provide real-time, streaming communication with the AI assistant. Use this for interactive chat experiences and live code analysis.

---

## Overview

| Hub | URL | Purpose |
|-----|-----|---------|
| **ChatHub** | `/hubs/chat` | Real-time AI conversation |
| **CodeHub** | `/hubs/code` | Real-time code analysis |

**Benefits over REST API:**
- Streaming responses (see AI typing in real-time)
- Persistent connection (lower latency)
- Bi-directional communication
- Automatic reconnection

---

## Quick Start

### JavaScript/TypeScript

```bash
npm install @microsoft/signalr
```

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat")
    .withAutomaticReconnect()
    .build();

// Handle streaming response
connection.on("ResponseChunk", (chunk) => {
    process.stdout.write(chunk);
});

connection.on("ResponseComplete", (fullResponse) => {
    console.log("\n\nComplete!");
});

// Connect and send message
await connection.start();
await connection.invoke("SendMessage", "Explain async/await in C#");
```

### C# Client

```bash
dotnet add package Microsoft.AspNetCore.SignalR.Client
```

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5000/hubs/chat")
    .WithAutomaticReconnect()
    .Build();

connection.On<string>("ResponseChunk", chunk => Console.Write(chunk));
connection.On<string>("ResponseComplete", _ => Console.WriteLine("\n\nDone!"));

await connection.StartAsync();
await connection.InvokeAsync("SendMessage", "What is dependency injection?");
```

---

## ChatHub Reference

### Connection Events

| Event | Parameters | Description |
|-------|------------|-------------|
| `Connected` | `{ConnectionId}` | Connection established |
| `ResponseStarted` | - | AI started generating |
| `ResponseChunk` | `string chunk` | Streaming text chunk |
| `ResponseComplete` | `string fullResponse` | Generation complete |
| `HistoryCleared` | - | Conversation cleared |
| `History` | `ChatMessage[]` | Conversation history |
| `Error` | `string message` | Error occurred |

### Methods

#### SendMessage(message)
Send a message and receive streaming response.

```javascript
await connection.invoke("SendMessage", "How do I implement caching?");
```

**Events triggered:**
1. `ResponseStarted`
2. `ResponseChunk` (multiple times)
3. `ResponseComplete`

#### ClearHistory()
Clear conversation history for fresh start.

```javascript
await connection.invoke("ClearHistory");
```

**Events triggered:** `HistoryCleared`

#### GetHistory()
Get current conversation history.

```javascript
await connection.invoke("GetHistory");
```

**Events triggered:** `History`

---

## ChatHub Examples

### Example 1: Simple Chat

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat")
    .build();

let fullResponse = "";

connection.on("ResponseChunk", (chunk) => {
    fullResponse += chunk;
    // Update UI with streaming text
    document.getElementById("response").innerText = fullResponse;
});

connection.on("ResponseComplete", () => {
    console.log("AI finished responding");
});

await connection.start();
await connection.invoke("SendMessage", "Hello!");
```

### Example 2: Chat with History Display

```javascript
connection.on("History", (messages) => {
    messages.forEach(msg => {
        console.log(`[${msg.role}]: ${msg.content}`);
    });
});

// Get history
await connection.invoke("GetHistory");

// Send new message
await connection.invoke("SendMessage", "Continue from where we left off");
```

### Example 3: Error Handling

```javascript
connection.on("Error", (error) => {
    console.error("Error:", error);
    // Show error to user
    alert(`An error occurred: ${error}`);
});

connection.onclose((error) => {
    console.log("Connection closed:", error);
    // Attempt reconnect
});

connection.onreconnecting((error) => {
    console.log("Reconnecting...");
});
```

---

## CodeHub Reference

### Connection Events

| Event | Parameters | Description |
|-------|------------|-------------|
| `FileAnalyzed` | `CodeStructure` | File parsing complete |
| `SearchResults` | `SearchResult[]` | Search results |
| `ProjectAnalyzed` | `ProjectStructure` | Project analysis done |
| `CommandStarted` | `string command` | Command execution started |
| `CommandResult` | `CommandResult` | Command execution complete |
| `AnalysisStarted` | - | Analysis started |
| `ResponseStarted` | - | AI response starting |
| `ResponseChunk` | `string chunk` | Streaming response |
| `ResponseComplete` | - | AI response done |
| `Error` | `string message` | Error occurred |

### Methods

#### AnalyzeFile(path)
Parse a file and extract structure.

```javascript
await connection.invoke("AnalyzeFile", "C:/project/Program.cs");
```

**Events triggered:** `FileAnalyzed`

#### SearchContent(pattern, filePattern?)
Search for content across files.

```javascript
await connection.invoke("SearchContent", "TODO:", "**/*.cs");
```

**Events triggered:** `SearchResults`

#### ExplainCode(code, language?)
Get AI explanation of code.

```javascript
await connection.invoke("ExplainCode", "public void Foo() { }", "csharp");
```

**Events triggered:** `ResponseStarted`, `ResponseChunk`, `ResponseComplete`

#### ReviewCode(code, language?)
Get AI code review.

```javascript
await connection.invoke("ReviewCode", codeString, "csharp");
```

**Events triggered:** `ResponseStarted`, `ResponseChunk`, `ResponseComplete`

#### AnalyzeProject(rootPath)
Analyze entire project.

```javascript
await connection.invoke("AnalyzeProject", "C:/myproject");
```

**Events triggered:** `AnalysisStarted`, `ProjectAnalyzed`

#### ExecuteCommand(command, workingDirectory?)
Execute a shell command.

```javascript
await connection.invoke("ExecuteCommand", "dotnet build", "C:/myproject");
```

**Events triggered:** `CommandStarted`, `CommandResult`

---

## CodeHub Examples

### Example 1: Analyze File

```javascript
const codeHub = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/code")
    .build();

codeHub.on("FileAnalyzed", (structure) => {
    console.log("File:", structure.filePath);
    console.log("Language:", structure.language);
    console.log("Symbols:");
    structure.symbols.forEach(s => {
        console.log(`  ${s.kind}: ${s.name} (line ${s.startLine})`);
    });
});

await codeHub.start();
await codeHub.invoke("AnalyzeFile", "C:/project/UserService.cs");
```

### Example 2: Search and Display Results

```javascript
codeHub.on("SearchResults", (results) => {
    results.forEach(result => {
        console.log(`${result.filePath}:${result.lineNumber}`);
        console.log(`  ${result.lineContent}`);
    });
});

await codeHub.invoke("SearchContent", "public class", "**/*.cs");
```

### Example 3: Stream Code Review

```javascript
let review = "";

codeHub.on("ResponseChunk", (chunk) => {
    review += chunk;
    updateReviewDisplay(review);
});

codeHub.on("ResponseComplete", () => {
    console.log("Review complete!");
});

const code = `
public void ProcessOrder(Order order) {
    if (order.Total > 0) {
        db.Orders.Add(order);
        SendEmail(order.Customer.Email);
    }
}
`;

await codeHub.invoke("ReviewCode", code, "csharp");
```

### Example 4: Execute Build Command

```javascript
codeHub.on("CommandResult", (result) => {
    console.log("Exit Code:", result.exitCode);
    console.log("Output:", result.standardOutput);
    if (result.standardError) {
        console.error("Errors:", result.standardError);
    }
});

await codeHub.invoke("ExecuteCommand", "dotnet build", "C:/myproject");
```

---

## Complete HTML Example

```html
<!DOCTYPE html>
<html>
<head>
    <title>AICompanion Chat</title>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/8.0.0/signalr.min.js"></script>
    <style>
        #chat { width: 600px; height: 400px; border: 1px solid #ccc; overflow-y: scroll; padding: 10px; }
        .user { color: blue; }
        .assistant { color: green; }
        #input { width: 500px; }
    </style>
</head>
<body>
    <h1>AICompanion Chat</h1>
    <div id="chat"></div>
    <input type="text" id="input" placeholder="Type your message...">
    <button onclick="sendMessage()">Send</button>
    <button onclick="clearHistory()">Clear</button>

    <script>
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("http://localhost:5000/hubs/chat")
            .withAutomaticReconnect()
            .build();

        let currentResponse = "";
        let responseDiv = null;

        connection.on("ResponseStarted", () => {
            currentResponse = "";
            responseDiv = document.createElement("div");
            responseDiv.className = "assistant";
            responseDiv.innerHTML = "<b>Assistant:</b> ";
            document.getElementById("chat").appendChild(responseDiv);
        });

        connection.on("ResponseChunk", (chunk) => {
            currentResponse += chunk;
            responseDiv.innerHTML = "<b>Assistant:</b> " + currentResponse;
            document.getElementById("chat").scrollTop = document.getElementById("chat").scrollHeight;
        });

        connection.on("ResponseComplete", () => {
            console.log("Complete");
        });

        connection.on("Error", (error) => {
            alert("Error: " + error);
        });

        connection.on("HistoryCleared", () => {
            document.getElementById("chat").innerHTML = "";
        });

        async function sendMessage() {
            const input = document.getElementById("input");
            const message = input.value;
            if (!message) return;

            // Add user message to chat
            const userDiv = document.createElement("div");
            userDiv.className = "user";
            userDiv.innerHTML = "<b>You:</b> " + message;
            document.getElementById("chat").appendChild(userDiv);

            input.value = "";
            await connection.invoke("SendMessage", message);
        }

        async function clearHistory() {
            await connection.invoke("ClearHistory");
        }

        // Enter key to send
        document.getElementById("input").addEventListener("keypress", (e) => {
            if (e.key === "Enter") sendMessage();
        });

        // Start connection
        connection.start().then(() => {
            console.log("Connected!");
        }).catch(err => {
            console.error("Connection error:", err);
        });
    </script>
</body>
</html>
```

---

## C# Complete Example

```csharp
using Microsoft.AspNetCore.SignalR.Client;

class Program
{
    static async Task Main()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/hubs/chat")
            .WithAutomaticReconnect()
            .Build();

        connection.On<string>("ResponseChunk", chunk =>
        {
            Console.Write(chunk);
        });

        connection.On<string>("ResponseComplete", _ =>
        {
            Console.WriteLine("\n--- Response complete ---\n");
        });

        connection.On<string>("Error", error =>
        {
            Console.WriteLine($"Error: {error}");
        });

        connection.Reconnecting += error =>
        {
            Console.WriteLine("Reconnecting...");
            return Task.CompletedTask;
        };

        await connection.StartAsync();
        Console.WriteLine("Connected! Type your message (or 'quit' to exit):\n");

        while (true)
        {
            Console.Write("You: ");
            var input = Console.ReadLine();

            if (input?.ToLower() == "quit") break;
            if (string.IsNullOrEmpty(input)) continue;

            await connection.InvokeAsync("SendMessage", input);

            // Wait for response to complete
            await Task.Delay(100);
            while (connection.State == HubConnectionState.Connected)
            {
                await Task.Delay(100);
                // Check if response is done (simplified)
            }
        }

        await connection.StopAsync();
    }
}
```

---

## Connection Management

### Automatic Reconnection

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat")
    .withAutomaticReconnect([0, 2000, 5000, 10000]) // Retry delays
    .build();
```

### Manual Reconnection

```javascript
connection.onclose(async () => {
    await startConnection();
});

async function startConnection() {
    try {
        await connection.start();
        console.log("Connected");
    } catch (err) {
        console.log("Retrying in 5s...");
        setTimeout(startConnection, 5000);
    }
}
```

### Connection State

```javascript
console.log(connection.state);
// Disconnected, Connecting, Connected, Disconnecting, Reconnecting
```

---

## CORS Configuration

The API allows SignalR from any origin. If you have CORS issues:

1. Check the URL is correct
2. Use credentials if required:

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat", {
        withCredentials: true
    })
    .build();
```

---

## Performance Tips

1. **Keep connection open** - Don't connect/disconnect frequently
2. **Use automatic reconnect** - Handle network issues gracefully
3. **Process chunks immediately** - Don't buffer unnecessarily
4. **Limit history** - Clear old conversations
5. **Handle errors** - Always listen for Error events
