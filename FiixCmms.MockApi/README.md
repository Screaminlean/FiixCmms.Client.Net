<div align="center">
  <img src="https://raw.githubusercontent.com/Screaminlean/FiixCmms.Client.Net/main/img/fiix_logo.png" alt="Fiix CMMS" width="200"/>
</div>

# Fiix CMMS Mock API

[![Build FiixCmms.MockApi](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-mockapi.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-mockapi.yml)

A local ASP.NET Core minimal API that simulates the Fiix CMMS JSON-RPC endpoint.
Lets you run all CLI examples and test the client library **without a real Fiix account**.

> **Disclaimer:** This is an independent, community-built project. I am not affiliated with, employed by, or sponsored by [Fiix Software](https://www.fiixsoftware.com/) or [Rockwell Automation](https://www.rockwellautomation.com/). I receive no compensation of any kind for this project. I simply use Fiix at my workplace and built this library to make .NET integration easier for others in the same position. Fiix and Rockwell Automation are trademarks of their respective owners.

## Purpose

- Zero-credential local development and testing
- Exercises the full client library stack (serialization, HMAC signing, request/response shapes)
- Verified to produce the same request/response contract as the live Fiix sandbox

## Running

```bash
dotnet run --project FiixCmms.MockApi
```

Starts on **http://localhost:5100** — the same URL baked into the CLI's default `appsettings.json`.

## What It Simulates

| Feature | Coverage |
|---------|----------|
| CRUD — Find, FindById, Add, Change, Remove | ✅ Full in-memory store |
| Filter (`intSysCode=?`, `strShort2=?`, `intCategoryID=? AND bolIsSite=?`) | ✅ Simple QL parser |
| Field projection (`fields = "id, strName, ..."`) | ✅ |
| Display-value fields (`dv_intCountryID`) | ✅ Returns mock placeholder string |
| RPC — Ping | ✅ Returns `"pong"` |
| RPC — GetTimezone | ✅ Returns mock Eastern Time data |
| RPC — GetAccessibleSites | ✅ Returns seeded site list |
| RPC — CustomFields | ✅ Returns mock metadata |
| RPC — All other documented methods | ✅ Returns empty success payload |
| Batch requests — find, add, mixed | ✅ Full sub-response data (objects, totalObjects, error) |
| HMAC-SHA256 signature validation | ✅ Rejects requests with invalid signatures |

> **Note — RPC on the live sandbox:** `GetTimezone` and `GetAccessibleSites` return
> `"Unknown action null"` on some Fiix sandbox tiers. The mock always succeeds for these
> to allow full local testing. See [CLI README](../FiixCmms.Client.Cli/README.md) for details.

## Seed Data

The in-memory store is pre-seeded with enough data to run every CLI example:

| Type | Records |
|------|---------|
| `AssetCategory` | Locations and Facilities (sysCode=1), Equipment (sysCode=2) |
| `Country` | Canada (strShort2=CA), United States (strShort2=US) |
| `Asset` | Main Plant (ID=20), Warehouse A (ID=21), Pump Station 1 (ID=22) |
| `WorkOrder` | 2 sample work orders (IDs 30, 31) |
| `User` | 2 sample users (IDs 40, 41) |

## HMAC Authentication

The mock validates every request using the same signing algorithm as the live Fiix API.
The default credentials (matching `appsettings.json` in the CLI) are:

| Key | Value |
|-----|-------|
| `AppKey` | `mock-app-key` |
| `AccessKey` | `mock-access-key` |
| `SecretKey` | `mock-secret-key` |

These are configured in `FiixCmms.MockApi/appsettings.json` under `MockCredentials`.
Requests signed with different credentials will receive a `401 Unauthorized` response.

## Using with the CLI

The CLI's `appsettings.json` already points at the mock by default — no setup needed.

**Terminal 1 — start the mock:**
```bash
dotnet run --project FiixCmms.MockApi
```

**Terminal 2 — run any CLI command:**
```bash
dotnet run --project FiixCmms.Client.Cli -- test-auth
dotnet run --project FiixCmms.Client.Cli -- crud
dotnet run --project FiixCmms.Client.Cli -- find Asset
dotnet run --project FiixCmms.Client.Cli -- rpc
dotnet run --project FiixCmms.Client.Cli -- rpc comprehensive
dotnet run --project FiixCmms.Client.Cli -- batch find
dotnet run --project FiixCmms.Client.Cli -- batch add 20
dotnet run --project FiixCmms.Client.Cli -- batch mixed
```

## Using with a Real Fiix Instance

Create `FiixCmms.Client.Cli/appsettings.local.json` with your real credentials:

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

The local file overrides the mock URL automatically — no code changes needed.

## Known Differences from the Live API

| Behaviour | Mock | Live Fiix Sandbox |
|-----------|------|-------------------|
| `GetTimezone` RPC | ✅ Always returns mock data | ⚠️ May return `Unknown action null` on some tiers |
| `GetAccessibleSites` RPC | ✅ Returns seeded site list | ⚠️ May return `Unknown action null` on some tiers |
| Foreign-key validation on Add/Change | ❌ Not enforced | ✅ Enforced (e.g. `intSiteID` must exist) |
| Batch rollback on failure | ❌ Each sub-request is independent | ✅ Transactional — one failure rolls back all |
| Total record counts | ✅ Reflects seeded data size | ✅ Reflects live database |

## Contributing

See [CONTRIBUTING.md](../CONTRIBUTING.md) for branch conventions, code style, and the PR checklist.

## Changelog

See [CHANGELOG.md](../CHANGELOG.md) for release history.

## License

Apache License 2.0 — see [LICENSE](../LICENSE).
