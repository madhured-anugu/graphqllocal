# App Status GraphQL API with Docker

## Overview
This is a .NET 8 GraphQL API designed to track and manage the status of 4 key application properties: `companion`, `current-streaming`, `bwo-24`, and `bwo-25`. It supports both SQLite database and JSON file storage, with real-time updates via GraphQL subscriptions. Perfect for coordinating status between multiple UI applications.

## Features
- **GraphQL API** using HotChocolate
- **Real-time Updates**: WebSocket subscriptions for status changes
- **Dual Data Sources**: SQLite database or JSON files
- **Docker Support**: Run without local .NET installation
- **CORS Enabled**: For frontend integration
- **Multi-App Coordination**: Designed for bwo-24, bwo-25, and companion apps

## Quick Start with Docker

### Prerequisites
- Docker and Docker Compose installed on your Mac

### Running the Application

1. **Build and run with Docker Compose:**
```bash
docker-compose up --build
docker-compose down && docker-compose up --build -d
```

Access URLs:

GraphQL API: http://localhost:5000/graphql
BWO-24 App: http://localhost:4201
BWO-25 App: http://localhost:4202
Companion App: http://localhost:4203


2. **Access the application:**
   - GraphQL Playground: http://localhost:5000/graphql
   - API Info: http://localhost:5000
   - WebSocket Subscriptions: ws://localhost:5000/graphql

### Data Source Configuration

The application can use either SQLite or JSON files:

- **SQLite** (default in production): Set `DataSource: "sqlite"` in appsettings.json
- **JSON Files** (default in development): Set `DataSource: "json"` in appsettings.Development.json

## App Status Model

The application tracks a single status object with these properties:
- `companion`: Status of the companion app ("active", "inactive", etc.)
- `currentStreaming`: Which app is currently streaming ("bwo-24", "bwo-25", "")
- `bwo24`: Status of the BWO-24 app
- `bwo25`: Status of the BWO-25 app
- `lastUpdated`: Timestamp of the last update

## GraphQL Queries

### Get Complete Status
```graphql
{
  status {
    id
    companion
    currentStreaming
    bwo24
    bwo25
    lastUpdated
  }
}
```

### Get Individual Status Properties
```graphql
{
  companionStatus
  currentStreaming
  bwo24Status
  bwo25Status
}
```

## GraphQL Mutations

### Update Complete Status
```graphql
mutation {
  updateStatus(input: {
    companion: "active"
    currentStreaming: "bwo-25"
    bwo24: "inactive"
    bwo25: "active"
  }) {
    id
    companion
    currentStreaming
    bwo24
    bwo25
    lastUpdated
  }
}
```

### Update Individual Properties
```graphql
# Update companion status
mutation {
  updateCompanionStatus(status: "inactive") {
    companion
    lastUpdated
  }
}

# Update current streaming
mutation {
  updateCurrentStreaming(status: "bwo-24") {
    currentStreaming
    lastUpdated
  }
}

# Update BWO-24 status
mutation {
  updateBwo24Status(status: "active") {
    bwo24
    lastUpdated
  }
}

# Update BWO-25 status
mutation {
  updateBwo25Status(status: "inactive") {
    bwo25
    lastUpdated
  }
}
```

## GraphQL Subscriptions (Real-time Updates)

### Single Subscription for All Status Changes
All UI applications (bwo-24, bwo-25, companion) listen to one subscription and update themselves based on the complete status object:

```graphql
subscription {
  onStatusChanged {
    id
    companion
    currentStreaming
    bwo24
    bwo25
    lastUpdated
  }
}
```

Each UI app can then check the relevant properties and update their state accordingly. For example:
- **BWO-24 app** watches `bwo24` and `currentStreaming` properties
- **BWO-25 app** watches `bwo25` and `currentStreaming` properties  
- **Companion app** watches all properties to display system status

## UI App Integration

Your three UI applications (bwo-24, bwo-25, companion) can:

1. **Query current status** on startup
2. **Update their own status** when state changes
3. **Subscribe to real-time updates** to react to other apps' changes
4. **Update current streaming** when they start/stop streaming

### Example Integration Pattern:
```javascript
// All UI apps use the same subscription
const SUBSCRIBE_STATUS_CHANGES = `
  subscription {
    onStatusChanged {
      companion
      currentStreaming
      bwo24
      bwo25
      lastUpdated
    }
  }
`;

// Each app handles the update based on their needs
// BWO-24 App:
if (statusUpdate.bwo24 !== previousStatus.bwo24) {
  // Update BWO-24 specific UI
}
if (statusUpdate.currentStreaming === "bwo-24") {
  // Show streaming indicator
}

// BWO-25 App:
if (statusUpdate.bwo25 !== previousStatus.bwo25) {
  // Update BWO-25 specific UI
}

// Companion App:
// Update all status indicators based on complete status
```

## Development Commands

### Using Docker (Recommended)
```bash
# Build and run
docker-compose up --build

# Run in background
docker-compose up -d

# Stop the application
docker-compose down

# View logs
docker-compose logs -f
```

### Direct Docker Commands
```bash
# Build the image
docker build -t app-status-api .

# Run the container
docker run -p 5000:5000 -v $(pwd)/data:/app/data app-status-api
```

## File Structure
```
├── Data/
│   └── AppDbContext.cs          # Entity Framework context
├── GraphQL/
│   ├── Query.cs                 # GraphQL queries
│   ├── Mutation.cs              # GraphQL mutations
│   └── Subscription.cs          # GraphQL subscriptions
├── Models/
│   └── Models.cs                # AppStatus model
├── Services/
│   └── JsonDataService.cs       # JSON file data service
├── data/                        # Data storage directory
│   ├── status.json              # JSON status file
│   └── app.db                   # SQLite database
├── Dockerfile                   # Docker configuration
├── docker-compose.yml           # Docker Compose configuration
├── Program.cs                   # Application entry point
└── GraphQLApp.csproj           # Project file
```

## Data Storage

### SQLite Database
- Database file: `data/app.db`
- Single table: `AppStatus`
- Automatically created with initial data

### JSON Files
- Status file: `data/status.json`
- Simple file-based storage
- Automatically initialized with default values

## WebSocket Subscriptions

The API supports real-time updates via WebSocket subscriptions:
- **Endpoint**: `ws://localhost:5000/graphql`
- **Protocol**: GraphQL over WebSocket
- **Use Case**: UI apps can subscribe to get instant notifications when status changes

## Environment Variables

You can override settings using environment variables:

```bash
# Set data source
DATASOURCE=sqlite  # or "json"

# Set connection string
CONNECTIONSTRINGS__DEFAULTCONNECTION="Data Source=data/app.db"
```

## Example Use Cases

1. **BWO-24 app starts**: Updates `bwo24` to "active" and `currentStreaming` to "bwo-24"
2. **BWO-25 app receives update**: Subscription notifies it that BWO-24 is now streaming
3. **Companion app monitors**: Subscribes to all changes to display current system status
4. **BWO-24 stops streaming**: Updates `currentStreaming` to "" and `bwo24` to "idle"

## Troubleshooting

1. **Port already in use**: Change the port in docker-compose.yml
2. **Permission issues**: Ensure the data directory is writable
3. **WebSocket connection fails**: Check firewall settings and CORS configuration
4. **Docker not found**: Install Docker Desktop for Mac

## Next Steps

1. Add authentication for secure access
2. Implement status history tracking
3. Add health check endpoints
4. Create client libraries for easy integration
5. Add logging and monitoring
