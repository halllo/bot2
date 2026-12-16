using Bot2;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Hosting.AspNetCore;
using Microsoft.Agents.Storage;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Validators;

var builder = WebApplication.CreateBuilder(args);

// The SDK sends replies through IHttpClientFactory but does not register it itself.
builder.Services.AddHttpClient();
builder.AddAgent<EchoAgent>();

// MemoryStorage loses state on restart. Use persistent storage
// (for example Azure Blob or Cosmos DB) in production.
builder.Services.AddSingleton<IStorage, MemoryStorage>();

// Validate the tokens Azure Bot Service sends with each request.
// Off in the Playground environment (appsettings.Playground.json), which sends no token.
bool requireAuth = builder.Configuration.GetValue("TokenValidation:Enabled", true);

builder.Services
    .AddAuthentication()
    .AddJwtBearer("bot_auth", options =>
    {
        options.SaveToken = true;
        options.Authority = "https://login.botframework.com/v1";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5),
            ValidIssuers = ["https://api.botframework.com"],
            ValidAudiences = builder.Configuration.GetSection("TokenValidation:Audiences").Get<string[]>(),
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
        };
        options.TokenValidationParameters.EnableAadSigningKeyIssuerValidation();
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("BotPolicy", policy =>
    {
        policy.AuthenticationSchemes.Add("bot_auth");
        policy.RequireAuthenticatedUser();
    });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "bot2 is running");

var messages = app.MapPost("/api/messages",
    (HttpRequest request, HttpResponse response, IAgentHttpAdapter adapter, IAgent agent, CancellationToken cancellationToken) =>
        adapter.ProcessAsync(request, response, agent, cancellationToken));

if (requireAuth)
{
    messages.RequireAuthorization("BotPolicy");
}

app.Run();
