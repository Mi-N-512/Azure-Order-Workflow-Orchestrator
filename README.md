# Cloud Order Workflow Orchestrator

Runs durable activities for order confirmation, inventory adjustment and payment notification.

## Implemented behavior and limitations

Runs durable activities for order confirmation, inventory adjustment and payment notification.

Activities return status strings; they do not change real inventory or process payments. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: Azure Functions v4.
- Application type: HTTP-triggered cloud function.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `Function1.cs`, `Program.cs`.

## Important structure

- `DurableFunctions_Khumalo.csproj`
- `DurableFunctions_Khumalo.sln`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "DurableFunctions_Khumalo.csproj"
```

Declared dependencies:

- `Microsoft.Azure.Functions.Worker` 1.22.0
- `Microsoft.Azure.Functions.Worker.Extensions.DurableTask` 1.1.4
- `Microsoft.Azure.Functions.Worker.Extensions.Http` 3.2.0
- `Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore` 1.3.2
- `Microsoft.Azure.Functions.Worker.Sdk` 1.17.2
- `Microsoft.ApplicationInsights.WorkerService` 2.22.0
- `Microsoft.Azure.Functions.Worker.ApplicationInsights` 1.2.0

### Build

```powershell
dotnet build "DurableFunctions_Khumalo.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
func start
```

## Environment and local configuration

No required environment variables are read by the implemented code.

Copy `local.settings.example.json` to `local.settings.json` in the function project directory, then set your own `Values.AzureWebJobsStorage` and the worker runtime. Install Azure Functions Core Tools v4.

Configuration files: `local.settings.example.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

Azure integration requires the configured storage account/resources. Storage functions and queue/table code create resources only where their source explicitly calls CreateIfNotExists. Azure Files shares must already exist. No production services were invoked during verification.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
