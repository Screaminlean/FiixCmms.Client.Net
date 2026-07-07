<div align="center">
  <img src="img/fiix_logo.png" alt="Fiix CMMS" width="200"/>
</div>

# FiixCmms.Client.Net

A .NET 8 / .NET 10 client library for the [Fiix CMMS API](https://fiixlabs.github.io/api-documentation/), ported from the official Java client. Supports full CRUD, RPC, and Batch operations with async/await throughout. Integrates with Microsoft DI via `AddFiixClient()`.

> **Disclaimer:** This is an independent, community-built library. I am not affiliated with, employed by, or sponsored by [Fiix Software](https://www.fiixsoftware.com/) or [Rockwell Automation](https://www.rockwellautomation.com/). I receive no compensation of any kind for this project. I simply use Fiix at my workplace and built this library to make .NET integration easier for others in the same position. Fiix and Rockwell Automation are trademarks of their respective owners.

## 🔑 Licensing & Commercial Use
This project is dual-licensed under the **GNU General Public License v3 (GPLv3)**. 

It is 100% free to use, modify, and distribute for open-source community projects. However, because GPLv3 is a strong copyleft license, any software that incorporates this library must also be open-sourced under the GPLv3. 

**Enterprise & Commercial Use:** 
If your organization integrates this library with proprietary internal backends, closed-source factory-floor systems (MES/ERP), or requires exemption from copyleft restrictions, you must acquire a **Commercial License**. 

For corporate licensing terms and inquiries, please reach out via the project profile contact lines.

## Status

| Project | Build | NuGet |
|---------|-------|-------|
| `FiixCmms.Client` | [![net8](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-client-net8.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-client-net8.yml) [![net10](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-client-net10.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-client-net10.yml) | [![NuGet](https://img.shields.io/nuget/v/FiixCmms.Client)](https://www.nuget.org/packages/FiixCmms.Client/) |
| `FiixCmms.Client.Cli` | [![Build FiixCmms.Client.Cli](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-cli.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-cli.yml) | — |
| `FiixCmms.MockApi` | [![Build FiixCmms.MockApi](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-mockapi.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-mockapi.yml) | — |

## Table of Contents

- [Status](#status)

- [Overview](#overview)
- [Project Structure](#project-structure)
- [Local Development (No Fiix Account Needed)](#local-development-no-fiix-account-needed)
- [Installation](#installation)
- [Configuration](#configuration)
- [Quick Start](#quick-start)
- [CRUD Operations](#crud-operations)
- [RPC Methods](#rpc-methods)
- [Batch Operations](#batch-operations)
- [Error Handling](#error-handling)
- [Field Naming Convention](#field-naming-convention)
- [Display Values](#display-values)
- [Design Philosophy](#design-philosophy)
- [CLI Testing Tool](#cli-testing-tool)
- [API Compatibility Notes](#api-compatibility-notes)
- [CI/CD & Release](#cicd--release)
- [Community & Support](#community--support)
- [Contributing](#contributing)
- [Changelog](#changelog)
- [Resources](#resources)
- [License](#license)

---

## Overview

**API Version:** 2.48.1  
**Target Frameworks:** .NET 8 (`net8.0`), .NET 10 (`net10.0`)  
**Serialization:** System.Text.Json  
**Authentication:** HMAC SHA256

### API Coverage

| API Family | Coverage | Operations |
|------------|----------|------------|
| **CRUD**   | ✅ 100%  | Add, Find, FindById, Change, Remove |
| **RPC**    | ✅ 100%  | All 18 documented methods |
| **Batch**  | ✅ 100%  | Atomic multi-operation execution |
| **Cancellation** | ✅ | All async methods accept `CancellationToken` |
| **DI / IHttpClientFactory** | ✅ | `AddFiixClient()` for `IServiceCollection` |

---

## Project Structure

```
FiixCmms.Client.Net/
├── FiixCmms.Client/                  # Core library
│   ├── Api/
│   │   ├── Batch/                    # Batch request/response types
│   │   ├── Crud/                     # CRUD request/response types
│   │   │   ├── FindFilter.cs         # Query language filter
│   │   │   ├── FindRequest.cs / FindResponse.cs
│   │   │   ├── FindByIdRequest.cs / FindByIdResponse.cs
│   │   │   ├── AddRequest.cs / AddResponse.cs
│   │   │   ├── ChangeRequest.cs / ChangeResponse.cs
│   │   │   └── RemoveRequest.cs / RemoveResponse.cs
│   │   ├── Rpc/                      # RPC request/response types
│   │   ├── Request.cs / Response.cs  # Base classes
│   │   └── ApiError.cs
│   ├── Format/
│   │   └── JsonFormat.cs             # JSON serialization with Fiix naming policy
│   ├── Interfaces/
│   │   ├── ICredentials.cs
│   │   ├── IFormat.cs
│   │   └── ITransport.cs
│   ├── Models/                       # 107 DTO classes
│   │   ├── ClientCmmsDto.cs          # Base DTO with ExtraFields support
│   │   ├── Asset.cs
│   │   ├── WorkOrder.cs
│   │   ├── User.cs
│   │   └── ... (104 more)
│   ├── Transport/
│   │   └── HttpTransport.cs
│   ├── BasicCredentials.cs
│   └── FiixCmmsClient.cs             # Main client facade
│
├── FiixCmms.Client.Cli/              # CLI testing tool
│   ├── Examples/
│   │   ├── Rpc/
│   │   │   ├── AllRpcMethods.cs      # Helpers for all 18 RPC methods
│   │   │   └── ComprehensiveRpcExamples.cs
│   │   ├── CrudExample.cs
│   │   ├── FindExamples.cs
│   │   ├── BatchExamples.cs
│   │   ├── RpcExamples.cs
│   │   ├── TestConnection.cs
│   │   └── DiagnosticsExample.cs
│   ├── Program.cs
│   ├── FiixCmmsSettings.cs
│   └── appsettings.json              # Default: points at local mock API
│
└── FiixCmms.MockApi/                 # Local mock API (no Fiix account needed)
    ├── Auth/
    │   └── SignatureValidator.cs      # HMAC-SHA256 request validation
    ├── Handlers/
    │   ├── CrudHandler.cs            # In-memory CRUD
    │   ├── RpcHandler.cs             # Mock RPC responses
    │   └── BatchHandler.cs           # Batch fan-out
    ├── Store/
    │   └── InMemoryStore.cs          # Seeded test data
    ├── appsettings.json              # Mock credentials config
    └── Program.cs                    # ASP.NET minimal API entrypoint
```

---

## Local Development (No Fiix Account Needed)

A fully functional mock API is included. It validates HMAC-SHA256 signatures and serves all CLI commands from an in-memory data store — no Fiix account or sandbox required.

**Terminal 1 — start the mock API:**
```bash
cd FiixCmms.MockApi
dotnet run
```
Listens on `http://localhost:5100`. The CLI's default `appsettings.json` already points here.

**Terminal 2 — run CLI commands:**
```bash
cd FiixCmms.Client.Cli
dotnet run -- test-auth          # verify HMAC auth works
dotnet run -- crud               # full create/update/find/delete cycle
dotnet run -- find Asset         # list seeded assets
dotnet run -- rpc                # ping, timezone, sites, custom-fields
dotnet run -- batch find         # batch find across multiple entity types
dotnet run -- batch mixed        # mixed RPC + CRUD in one request
dotnet run -- batch add 20       # transactional batch create
dotnet run -- help               # all available commands
```

> To use a **real Fiix instance** instead, create `FiixCmms.Client.Cli/appsettings.local.json` with your credentials — it overrides the defaults automatically. See [`FiixCmms.Client.Cli/README.md`](FiixCmms.Client.Cli/README.md).

---

## Installation

### NuGet (recommended)

[![NuGet](https://img.shields.io/nuget/v/FiixCmms.Client)](https://www.nuget.org/packages/FiixCmms.Client/)

```bash
dotnet add package FiixCmms.Client
```

Or search for **FiixCmms.Client** in the Visual Studio NuGet Package Manager.

### From source

Clone the repo and add a project reference:

```bash
dotnet add reference ../FiixCmms.Client/FiixCmms.Client.csproj
```

---

## Configuration

Create `appsettings.local.json` in the CLI project (or configure programmatically):

```json
{
  "FiixCmms": {
    "BaseUri": "https://yourinstance.fiixsandbox.com/api/",
    "AppKey": "your-app-key",
    "AccessKey": "your-access-key",
    "SecretKey": "your-secret-key"
  }
}
```

---

## Quick Start

### With Microsoft DI (ASP.NET Core / hosted apps — recommended)

```csharp
// Program.cs
using FiixCmms.Client.Extensions;

builder.Services.AddFiixClient(options =>
{
    options.AppKey    = builder.Configuration["Fiix:AppKey"]!;
    options.AccessKey = builder.Configuration["Fiix:AccessKey"]!;
    options.SecretKey = builder.Configuration["Fiix:SecretKey"]!;
    options.BaseUri   = builder.Configuration["Fiix:BaseUri"]!;
});

// Inject and use:
public class AssetService(FiixCmmsClient client)
{
    public async Task<List<Asset>> GetAllAsync(CancellationToken ct = default)
    {
        var request = client.PrepareFind<Asset>();
        request.Fields = "id, strName";
        var response = await client.FindAsync(request, ct);
        return response.Objects ?? [];
    }
}
```

### Without DI (console apps / scripts)

```csharp
using FiixCmms.Client;
using FiixCmms.Client.Models;

var credentials = new BasicCredentials(
    appKey: "your-app-key",
    accessKey: "your-access-key",
    secretKey: "your-secret-key"
);

var client = new FiixCmmsClient(
    credentials,
    baseUri: "https://yourinstance.fiixsandbox.com/api/"
);

// Find a work order by ID
var request = client.PrepareFindById<WorkOrder>();
request.Id = 12345;
request.Fields = "id, strCode, strDescription";

var response = await client.FindByIdAsync(request);
if (response.Error == null)
{
    Console.WriteLine($"Work Order: {response.Object?.StrCode}");
}
```

---

## CRUD Operations

### Find by ID

```csharp
var request = client.PrepareFindById<Asset>();
request.Id = 12345;
request.Fields = "id, strName, strCode";

var response = await client.FindByIdAsync(request);
if (response.Error == null)
{
    var asset = response.Object;
    Console.WriteLine($"{asset.StrName} ({asset.StrCode})");
}
```

**Response:** `{ "object": { ... } }`

### Find with Filters

```csharp
var request = client.PrepareFind<WorkOrder>();
request.Filters = new List<FindFilter>
{
    new FindFilter
    {
        Ql = "intWorkOrderStatusID=? AND bolIsActive=?",
        Parameters = new List<object> { 1, 1L }
    }
};
request.Fields = "id, strCode, strDescription";
request.OrderBy = "id DESC";
request.Limit = 10;

var response = await client.FindAsync(request);
foreach (var wo in response.Objects ?? new List<WorkOrder>())
{
    Console.WriteLine($"{wo.StrCode}: {wo.StrDescription}");
}
```

**Response:** `{ "objects": [ ... ] }`

#### Filter Query Language

The `Ql` property uses `?` placeholders with `Parameters`:

```csharp
// Equality
{ Ql = "intSiteID = ?", Parameters = new List<object> { 1 } }

// Multiple conditions
{ Ql = "intSiteID = ? AND bolIsActive = ?", Parameters = new List<object> { 1, 1L } }

// String match
{ Ql = "strName LIKE ?", Parameters = new List<object> { "%pump%" } }
```

**Supported Operators:** `=`, `!=`, `>`, `<`, `>=`, `<=`, `LIKE`, `AND`, `OR`, `IS NULL`, `IS NOT NULL`

### Add (Create)

```csharp
var request = client.PrepareAdd<Asset>();
request.Object = new Asset
{
    StrName = "New Equipment",
    StrCode = "EQ-001",
    IntSiteID = 1
};
request.Fields = "id, strName, strCode";

var response = await client.AddAsync(request);
Console.WriteLine($"Created ID: {response.Object?.Id}");
```

**Response:** `{ "object": { ... } }`

### Change (Update)

```csharp
var request = client.PrepareChange<Asset>();
request.Object = new Asset
{
    Id = 12345,
    StrName = "Updated Name",
    StrDescription = "Updated Description"
};
request.ChangeFields = "strName, strDescription"; // Only these fields are written
request.Fields = "id, strName, strDescription";    // Fields returned in response

var response = await client.ChangeAsync(request);
```

> **Important:** Only fields listed in `ChangeFields` are updated, even if other properties are set on `Object`.

**Response:** `{ "object": { ... } }`

### Remove (Delete)

```csharp
var request = client.PrepareRemove<Asset>();
request.Id = 12345;

var response = await client.RemoveAsync(request);
Console.WriteLine($"Removed {response.Count} record(s)");
```

**Response:** `{ "success": true }`

---

## RPC Methods

All 18 documented Fiix RPC methods are implemented.

### Basic RPC (no parameters)

```csharp
var request = client.PrepareRpc();
request.Name = "Ping";

var response = await client.RpcAsync(request);
if (response.Error == null)
{
    Console.WriteLine("Server is up!");
}
```

### Parameterized RPC

```csharp
var request = client.PrepareParameterizedRpc();
request.Name = "CustomFields";
request.Action = "getWorkOrderCustomFieldsMetaData";
// request.Parameters = new Dictionary<string, object> { ... };

var response = await client.RpcAsync<dynamic>(request);
```

### Available RPC Methods

| Category | Method | Description |
|----------|--------|-------------|
| Connectivity | `Ping` | Test server connectivity |
| Connectivity | `GetTimezone` | Get server timezone |
| Connectivity | `GetAccessibleSites` | Sites accessible to current user |
| Assets | `AssetResolved` | Resolved asset info with related data |
| Calendar | `Calendar` | Calendar information |
| Scheduling | `ScheduleTriggerAssetEvent` | Asset event scheduling |
| Scheduling | `ScheduleTriggerCommon` | Common schedule trigger |
| Scheduling | `ScheduleTriggerMeterReading` | Meter reading trigger |
| Scheduling | `ScheduleTriggerTime` | Time-based trigger |
| Work Orders | `WorkOrderLog` | Work order log entries |
| Work Orders | `FollowOnWorkOrders` | Follow-on work orders |
| Work Orders | `TaskGroupsToWorkOrder` | Convert task groups to WOs |
| Custom Fields | `CustomFields` | Custom field operations |
| Inventory | `StocksReceived` | Received stock information |
| Audit | `ActivityLog` | Activity log entries |
| Audit | `AuditTrail` | Audit trail information |
| Reporting | `DashboardWidget` | Dashboard widget data |
| Reporting | `DataExport` | Data export |

### RPC Client Methods

```csharp
// Basic RPC
public async Task<RpcResponse> RpcAsync(RpcRequest request, CancellationToken ct = default)

// Parameterized RPC
public async Task<ParameterizedRpcResponse<T>> RpcAsync<T>(ParameterizedRpcRequest request, CancellationToken ct = default) where T : class

// Paged RPC
public async Task<PagedResponse<T>> RpcPagedAsync<T>(RpcRequest request, CancellationToken ct = default) where T : class
```

---

## Batch Operations

Execute multiple CRUD and/or RPC operations in a single HTTP request. The entire batch is transactional — if any operation fails, all are rolled back.

### Basic Batch

```csharp
var batch = client.PrepareBatch();

// Add multiple operations
var assetReq = client.PrepareFind<Asset>();
assetReq.Fields = "id, strName";
assetReq.Limit = 10;
batch.Requests.Add(assetReq);

var pingReq = client.PrepareRpc();
pingReq.Name = "Ping";
batch.Requests.Add(pingReq);

var response = await client.BatchAsync(batch);

if (response.Error == null)
{
    // response.Responses[0] = Asset find results
    // response.Responses[1] = Ping result
    Console.WriteLine($"Got {response.Responses.Count} responses");
}
```

### Transactional Creates

```csharp
var batch = client.PrepareBatch();

for (int i = 1; i <= 3; i++)
{
    var addReq = client.PrepareAdd<Asset>();
    addReq.Object = new Asset { StrName = $"Asset {i}", IntSiteID = siteId };
    addReq.Fields = "id, strName";
    batch.Requests.Add(addReq);
}

// All three assets are created, or none are (transactional)
var response = await client.BatchAsync(batch);
```

### Performance

| Approach | Requests | Time (est.) |
|----------|----------|-------------|
| 4 individual calls | 4 | ~600ms |
| 1 batch call | 1 | ~200ms (~67% faster) |

### Best Practices

- Recommended batch size: 10–50 operations
- Split unrelated operations into separate batches to limit rollback scope
- Track response ordering — responses match request order exactly

---

## Cancellation

All async methods accept an optional `CancellationToken` as their last parameter — fully compatible with WPF cancel buttons, `CancellationTokenSource` timeouts, and ASP.NET request lifetimes.

```csharp
// Cancel button in WPF
var cts = new CancellationTokenSource();
cancelButton.Click += (_, _) => cts.Cancel();

var response = await client.FindAsync(request, cts.Token);

if (response.Error?.Leg == "CLIENT_REQUEST_CANCELLED")
    statusBar.Text = "Search cancelled.";
```

```csharp
// Timeout after 10 seconds
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var response = await client.BatchAsync(batch, cts.Token);
```

Cancellation is surfaced through the standard `response.Error` — it never throws, so existing error-handling code requires no changes.

| `response.Error.Leg` | Cause |
|----------------------|-------|
| `CLIENT_REQUEST_CANCELLED` | `CancellationToken` was signalled by the caller |
| `CLIENT_REQUEST_SEND_OR_RECEIVE` | `HttpClient` timeout (no token signalled) |

---

## Error Handling

All responses include an `Error` property:

```csharp
var response = await client.FindByIdAsync(request);

if (response.Error != null)
{
    Console.WriteLine($"Error: {response.Error.Message}");
    Console.WriteLine($"Code:  {response.Error.Code}");
    Console.WriteLine($"Leg:   {response.Error.Leg}");
    return;
}

// Safe to use response.Object here
```

---

## Field Naming Convention

The Fiix API uses Hungarian notation. Properties in the .NET DTOs use PascalCase and are serialized back to their original casing via `FiixPropertyNamingPolicy` (lowercase first character, rest preserved):

| Prefix | Type | Example field | .NET Property |
|--------|------|---------------|---------------|
| `int`  | Integer | `intSiteID` | `IntSiteID` |
| `str`  | String | `strName` | `StrName` |
| `dtt`  | DateTime | `dttDateCreated` | `DttDateCreated` |
| `bol`  | Boolean | `bolIsActive` | `BolIsActive` |
| `dbl`  | Double | `dblHourlyRate` | `DblHourlyRate` |
| `qty`  | Quantity | `qtyOnHand` | `QtyOnHand` |

---

## Display Values

Request `dv_`-prefixed fields to receive human-readable display values for foreign-key fields. They are returned in `ExtraFields` on the DTO:

```csharp
request.Fields = "id, strName, intCategoryID, dv_intCategoryID";

// Response:
// asset.IntCategoryID          => 5
// asset.ExtraFields["dv_intCategoryID"] => "Pumps"
```

---

## Design Philosophy

### Async-Only API

All network methods are `async` — there are no synchronous equivalents. This matches modern .NET libraries (HttpClient, Azure SDK, EF Core) and avoids deadlocks in UI and ASP.NET contexts.

```csharp
// ✅ Correct
public async Task<List<Asset>> GetAssetsAsync()
{
    var request = _client.PrepareFind<Asset>();
    var response = await _client.FindAsync(request);
    return response.Objects ?? new List<Asset>();
}

// ❌ Avoid — can deadlock
var response = _client.FindAsync(request).Result;
```

For legacy synchronous contexts only:

```csharp
var response = client.FindAsync(request).GetAwaiter().GetResult();
```

See: [Don't Block on Async Code](https://blog.stephencleary.com/2012/07/dont-block-on-async-code.html)

### Dependency Injection

`ITransport` and `IFormat` are swappable for testing:

```csharp
var transport = new HttpTransport(customHttpClient);
client.Transport = transport;
```

---

## CLI Testing Tool

The `FiixCmms.Client.Cli` project provides a command-line tool for exploring the API.

### Setup

```bash
cd FiixCmms.Client.Cli
# Create appsettings.local.json with your credentials (see Configuration above)
```

### Commands

```bash
# Authentication
dotnet run -- test-auth

# CRUD
dotnet run -- crud                     # Complete CRUD workflow
dotnet run -- find Asset               # Find all assets
dotnet run -- find Asset 12345         # Find asset by ID
dotnet run -- add                      # Add entity
dotnet run -- change                   # Update entity
dotnet run -- remove Asset 12345       # Delete entity

# RPC
dotnet run -- rpc                      # Basic RPC examples
dotnet run -- rpc ping                 # Test connectivity
dotnet run -- rpc timezone             # Get server timezone
dotnet run -- rpc sites                # Get accessible sites
dotnet run -- rpc custom-fields        # Custom fields example
dotnet run -- rpc comprehensive        # Test all 18 RPC methods

# Batch
dotnet run -- batch                    # All batch examples
dotnet run -- batch find               # Batch find multiple entity types
dotnet run -- batch add 1              # Batch create assets (transactional, site ID = 1)
dotnet run -- batch mixed              # Mixed CRUD + RPC batch

# Diagnostics
dotnet run -- diagnostics              # Serialization diagnostics
dotnet run -- help                     # Show all commands
```

---

## API Compatibility Notes

The implementation has been verified against the official Fiix API documentation (v2.48.1). The following items are confirmed correct:

| Feature | Status |
|---------|--------|
| `FindFilter` with Ql query language | ✅ Verified |
| `Filter.Parameters` list | ✅ Verified |
| `Fields` as comma-separated string | ✅ Verified |
| `OrderBy` support | ✅ Verified |
| `ChangeFields` parameter | ✅ Verified |
| Singular `Object` in Add/Change requests | ✅ Verified |
| Singular `Id` in Remove request | ✅ Verified |
| `Response.Object` / `Response.Objects` | ✅ Verified |
| Hungarian notation field naming | ✅ Verified |
| HMAC SHA256 authentication | ✅ Verified |
| `ExtraFields` for display values | ✅ Verified |

### Not Yet Implemented (Optional)

- Batch request support for callback-style patterns (the .NET client uses async/await instead — preferred)
- Synchronous wrapper methods (intentionally omitted; see Design Philosophy)

### Open Items to Verify Against a Live Instance

- Date/time serialization edge cases
- Null value handling in responses
- API-specific error codes

---

## CI/CD & Release

Pushing a `v*` tag triggers the publish workflow (`.github/workflows/publish.yml`) which:

1. Sets up .NET 8 and .NET 10 SDKs
2. Builds and packs `FiixCmms.Client`
3. Creates a **GitHub Release** for the tag and attaches the `.nupkg` and a binary ZIP as release artifacts
4. Publishes the package to **NuGet.org** via `NuGet/login@v1` (OIDC Trusted Publishing — no stored API key)

```bash
# commit and push all changes first
git add .
git commit -m "your message"
git push

# create and push the version tag
git tag v1.0.1-rc2
git push origin v1.0.1-rc2
```

> **Prerequisite:** NuGet.org Trusted Publisher must be configured for this repository under your NuGet account (`Screaminlean/FiixCmms.Client.Net`). An environment name is optional but recommended for RC and stable releases (e.g. `release`).

---

## Community & Support

Have a question, found a bug, or want to share feedback? Open a thread in [GitHub Discussions](https://github.com/Screaminlean/FiixCmms.Client.Net/discussions).

## Contributing

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for branch conventions, code style, the release tagging process, and the PR checklist before opening a pull request.

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for a full history of releases and notable changes.

## Resources

### Fiix Official
- [Fiix API Documentation](https://fiixlabs.github.io/api-documentation/)
- [Developer Guide](https://fiixlabs.github.io/api-documentation/guide.html)
- [API Reference](https://fiixlabs.github.io/api-documentation/index.html#/ApiDoc)
- [Fiix Support](https://www.fiixsoftware.com/support)

### Java SDK (official reference implementation)
- [fiix-cmms-client-java](https://github.com/fiixlabs/fiix-cmms-client-java) — official Java client this library is ported from
- [fiix-cmms-api-java-examples](https://github.com/fiixlabs/fiix-cmms-api-java-examples) — official Java examples (patterns apply directly to this library)

> **Java SDK users:** field names, action strings, filter syntax, and request/response shapes are identical. See the [Java SDK translation guide](FiixCmms.Client/README.md#coming-from-the-java-sdk) in the library README for the small .NET-specific differences.

---

## License

This project is licensed under the **Apache License 2.0**. See the [LICENSE](LICENSE) file for the full text.
