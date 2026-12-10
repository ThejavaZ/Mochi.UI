# Mochi.UI.HotReload

Advanced hot reload system for Mochi UI applications.

## Installation

```bash
dotnet add package Mochi.UI.HotReload
```

## What's Inside

### StatePersistence

Persists `UseState` values across hot reloads so your counter stays at 5 instead of resetting to 0:

```csharp
var persistence = new StatePersistence();
persistence.Save("counter-count", 42);
var restored = persistence.Load<int>("counter-count"); // 42
persistence.Clear(); // Remove all state
```

### HotReloadServer

HTTP server that runs inside your app to accept rebuild commands:

```csharp
var server = new HotReloadServer(5173, () =>
{
    // Trigger rebuild
});
server.Start();
// ... server running on http://localhost:5173
server.Stop();
```

Endpoints:
- `GET /health` — Check if server is running
- `POST /rebuild` — Trigger a rebuild

### HotReloadClient

Client that communicates with the running app:

```csharp
using var client = new HotReloadClient(5173);

bool isRunning = await client.IsServerRunningAsync();
bool success = await client.RequestRebuildAsync();
```

## How It Works

```text
mochi dev
    ↓
Starts dotnet watch + sets MOCHI_HOT_RELOAD=1
    ↓
App starts HotReloadServer on port 5173
    ↓
dotnet watch detects file change
    ↓
Rebuilds assembly
    ↓
HotReloadServer triggers app rebuild
    ↓
StatePersistence restores UseState values
    ↓
UI updates with preserved state
```

## Key Types

| Type | Description |
|------|-------------|
| `StatePersistence` | Save/restore state across reloads |
| `HotReloadServer` | HTTP server inside the app |
| `HotReloadClient` | CLI-side communication |

## Dependencies

- `Mochi.UI.Core`
- `Mochi.UI.Runtime`
