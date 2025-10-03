using GraphQLApp.Data;
using GraphQLApp.GraphQL;
using GraphQLApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var dataSource = builder.Configuration.GetValue<string>("DataSource") ?? "sqlite";
Console.WriteLine($"Using data source: {dataSource}");

// Add services to the container
if (dataSource.ToLower() == "sqlite")
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
            ?? "Data Source=data/app.db"));
}

// Always register JsonDataService (it will handle its own initialization)
builder.Services.AddSingleton<JsonDataService>();

// Add GraphQL services with subscriptions
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors();

// Add WebSocket support for subscriptions
app.UseWebSockets();

// Initialize database if using SQLite
if (dataSource.ToLower() == "sqlite")
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();
    }
}

app.MapGraphQL();

// Add a simple endpoint to show available endpoints
app.MapGet("/", () => Results.Json(new
{
    message = "App Status GraphQL API is running!",
    dataSource = dataSource,
    endpoints = new
    {
        graphql = "/graphql",
        playground = "/graphql (GET request with browser)",
        subscriptions = "ws://localhost:5000/graphql (WebSocket)"
    },
    sampleQueries = new
    {
        getStatus = "{ status { id companion currentStreaming bwo24 bwo25 lastUpdated } }",
        getCompanionStatus = "{ companionStatus }",
        getCurrentStreaming = "{ currentStreaming }",
        getBwo24Status = "{ bwo24Status }",
        getBwo25Status = "{ bwo25Status }"
    },
    sampleMutations = new
    {
        updateStatus = @"mutation { updateStatus(input: { companion: ""active"", currentStreaming: ""bwo-24"", bwo24: ""active"", bwo25: ""inactive"" }) { id companion currentStreaming bwo24 bwo25 lastUpdated } }",
        updateCompanion = @"mutation { updateCompanionStatus(status: ""inactive"") { companion lastUpdated } }",
        updateBwo24 = @"mutation { updateBwo24Status(status: ""active"") { bwo24 lastUpdated } }"
    },
    sampleSubscriptions = new
    {
        statusChanges = "subscription { onStatusChanged { id companion currentStreaming bwo24 bwo25 lastUpdated } }"
    }
}));

Console.WriteLine($"🚀 App Status GraphQL server starting...");
Console.WriteLine($"📊 Data source: {dataSource}");
Console.WriteLine($"🌐 GraphQL endpoint: http://localhost:5000/graphql");
Console.WriteLine($"🔌 WebSocket subscriptions: ws://localhost:5000/graphql");
Console.WriteLine($"📱 UI Apps (bwo-24, bwo-25, companion) can subscribe to real-time status updates!");

app.Run();
