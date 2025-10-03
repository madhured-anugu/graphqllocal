# Complete BWO Application System

## System Overview

This system consists of a GraphQL API backend and 3 web applications that demonstrate real-time status coordination:

- **GraphQL API**: Manages application status with real-time updates
- **BWO-24 App**: Legacy application (2024) with lower priority
- **BWO-25 App**: Current application (2025) with higher priority  
- **Companion App**: Monitoring dashboard for system overview

## Application Logic & Rules

### BWO-24 Application (Legacy - 2024)
1. **When BWO-24 comes online and BWO-25 is offline**: 
   - Set BWO-24 status to "active"
   - Set current streaming to "bwo-24"

2. **When BWO-24 comes online and BWO-25 is already online**:
   - Set BWO-24 status to "active" 
   - BWO-25 keeps streaming (newer year priority)

3. **When BWO-24 logs out**:
   - Set BWO-24 status to "inactive"
   - If BWO-24 was streaming, clear current streaming

### BWO-25 Application (Current - 2025)
1. **When BWO-25 comes online (regardless of BWO-24 status)**:
   - Set BWO-25 status to "active"
   - Set current streaming to "bwo-25" (current year priority)

2. **When BWO-25 logs out**:
   - Set BWO-25 status to "inactive" 
   - If BWO-25 was streaming, clear current streaming

### Companion Application (Monitor)
- Monitors all system status changes
- Displays real-time dashboard
- Can start/stop companion monitoring
- Logs all activity
- Does not interfere with BWO-24/BWO-25 streaming logic

## Quick Start

### Run Everything with Docker
```bash
cd /Users/bhairavbaba/apps/graphqlcsharp
docker-compose up --build
```

### Access the Applications
- **GraphQL API**: http://localhost:5000/graphql
- **BWO-24 App**: http://localhost:4201
- **BWO-25 App**: http://localhost:4202
- **Companion App**: http://localhost:4203

## Testing the System

### Scenario 1: BWO-24 First
1. Open BWO-24 app (http://localhost:4201)
2. Click "Go Online" → BWO-24 becomes active and starts streaming
3. Open BWO-25 app (http://localhost:4202) 
4. Click "Go Online" → BWO-25 takes over streaming (higher priority)
5. Open Companion app (http://localhost:4203) to monitor

### Scenario 2: BWO-25 First  
1. Open BWO-25 app (http://localhost:4202)
2. Click "Go Online" → BWO-25 becomes active and starts streaming
3. Open BWO-24 app (http://localhost:4201)
4. Click "Go Online" → BWO-24 becomes active but BWO-25 keeps streaming

### Scenario 3: Logout Testing
1. Have both apps online
2. Logout from BWO-25 → Streaming stops (if BWO-25 was streaming)
3. Logout from BWO-24 → No streaming change (BWO-25 has priority)

## Real-time Features

All applications use WebSocket subscriptions to get instant updates:

- **Status Changes**: All apps see status updates immediately
- **Streaming Changes**: Visual indicators update in real-time  
- **Activity Logging**: Companion app logs all changes
- **UI Synchronization**: Button states update automatically

## Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   BWO-24 App    │    │   BWO-25 App    │    │ Companion App   │
│   Port: 4201    │    │   Port: 4202    │    │   Port: 4203    │
└─────────┬───────┘    └─────────┬───────┘    └─────────┬───────┘
          │                      │                      │
          │              WebSocket Subscriptions        │
          │                      │                      │
          └──────────────────────┼──────────────────────┘
                                 │
                    ┌─────────────▼───────────────┐
                    │     GraphQL API Server      │
                    │       Port: 5000            │
                    │                             │
                    │  ┌─────────┐ ┌─────────┐   │
                    │  │ SQLite  │ │  JSON   │   │
                    │  │   DB    │ │ Files   │   │
                    │  └─────────┘ └─────────┘   │
                    └─────────────────────────────┘
```

## Status Model

```json
{
  "id": 1,
  "companion": "active|inactive",
  "currentStreaming": "bwo-24|bwo-25|",
  "bwo24": "active|inactive", 
  "bwo25": "active|inactive",
  "lastUpdated": "2025-10-02T00:00:00.000Z"
}
```

## Priority Rules Summary

1. **BWO-25 (2025) always has streaming priority** when it comes online
2. **BWO-24 (2024) can only stream** when BWO-25 is offline
3. **Companion app** monitors but doesn't control streaming
4. **Real-time updates** keep all apps synchronized

## Files Structure

```
graphqlcsharp/
├── GraphQL API (Backend)
│   ├── Data/AppDbContext.cs
│   ├── GraphQL/Query.cs, Mutation.cs, Subscription.cs
│   ├── Models/Models.cs
│   ├── Services/JsonDataService.cs
│   ├── Program.cs
│   └── Dockerfile
├── UI Apps (Frontend)
│   ├── bwo-24/index.html      # BWO-24 Application
│   ├── bwo-25/index.html      # BWO-25 Application  
│   └── companion/index.html   # Companion Monitor
├── data/
│   ├── status.json           # JSON data storage
│   └── app.db               # SQLite database
└── docker-compose.yml       # Complete system setup
```

## Development

### Manual Setup (without Docker)
1. Start GraphQL API: `dotnet run` (requires .NET 8)
2. Serve UI apps with any HTTP server:
   ```bash
   # Example with Python
   cd ui-apps/bwo-24 && python -m http.server 4201
   cd ui-apps/bwo-25 && python -m http.server 4202  
   cd ui-apps/companion && python -m http.server 4203
   ```

### Customization
- **Data Source**: Switch between JSON and SQLite in appsettings.json
- **Ports**: Modify docker-compose.yml to change ports
- **Styling**: Edit CSS in individual HTML files
- **Logic**: Modify JavaScript in each app's HTML file

## Troubleshooting

1. **Apps not updating**: Check WebSocket connection in browser console
2. **CORS issues**: Ensure GraphQL API is running on port 5000
3. **Port conflicts**: Modify ports in docker-compose.yml
4. **Data not persisting**: Check data volume mount in Docker

## Next Steps

1. Add authentication/authorization
2. Implement user management  
3. Add persistent activity logging
4. Create mobile-responsive designs
5. Add automated testing scenarios
