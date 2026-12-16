using Bot2;
using Microsoft.Agents.Hosting.AspNetCore;
using Microsoft.Agents.Storage;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Inbound token validation. On in Teams and Azure; switched off in the
// Playground environment (appsettings.Playground.json), which sends
// unauthenticated requests.
bool requireAuth = builder.Configuration.GetValue("TokenValidation:Enabled", true);

builder.AddAgentDefaults()
    .AddAgent<EchoAgent>()
    .AddAgentAuthorization(b => b.AddAgentAspNetAuthentication(), forceEnable: requireAuth);

// MemoryStorage loses state on restart. Use persistent storage
// (for example Azure Blob or Cosmos DB) in production.
builder.Services.AddSingleton<IStorage, MemoryStorage>();

WebApplication app = builder.Build();

app.UseAgents();

// GET "/" (health check) and POST "/api/messages".
app.MapDefaultAgentEndpoints();

app.Run();
