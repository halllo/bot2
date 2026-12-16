# bot2: Teams echo bot (Microsoft 365 Agents SDK, C#)

An echo bot built on the Microsoft 365 Agents SDK (.NET 10). The project is set up for the
Microsoft 365 Agents Toolkit in VS Code.

## Prerequisites

- .NET 10 SDK
- Node.js (used by Agents Playground)
- VS Code with the **Microsoft 365 Agents Toolkit** and **C# Dev Kit** extensions
- For Teams: a Microsoft 365 account that can upload custom apps
- For Azure: an Azure subscription

## Run it

Open the Run and Debug view, pick a configuration, then press F5.

| Configuration | What it needs | What happens |
| --- | --- | --- |
| **Debug in Microsoft 365 Agents Playground** | Nothing | Installs the Playground, starts the bot without auth, and opens a chat UI in your browser. |
| **Debug in Teams (Edge/Chrome)** | Microsoft 365 sign-in | Starts a dev tunnel, creates an Entra app and a bot registration, writes `appsettings.Development.json`, and opens Teams with the bot installed. |

To deploy to Azure, use the Agents Toolkit panel: **Provision**, then **Deploy**.
The bot runs on App Service and authenticates with a user-assigned managed identity,
so there is no secret to manage.

## Layout

| Path | Purpose |
| --- | --- |
| `EchoAgent.cs` | Bot logic: add routes here (`OnMessage`, `OnActivity`, ...) |
| `Program.cs` | Hosting: Bot Framework token validation, storage, `/api/messages` endpoint |
| `appsettings*.json` | Config. `TokenValidation:Enabled` switches inbound auth |
| `appPackage/` | Teams app manifest and icons. Update `developer` before publishing |
| `m365agents*.yml` | Toolkit lifecycle: playground / local / Azure |
| `env/` | Toolkit environment values (`*.user` files hold secrets and are git-ignored) |
| `infra/` | Bicep for App Service, managed identity and Azure Bot |

## Notes

- `MemoryStorage` loses conversation state on restart. Swap in Blob or Cosmos DB storage for production.
- Port 3978 is used everywhere.

## Next steps

- Deploy to Azure & Teams
- Sit in on calls (like <https://github.com/microsoftgraph/microsoft-graph-comms-samples>)
