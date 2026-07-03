<div align="center">
  <img src="https://raw.githubusercontent.com/Screaminlean/FiixCmms.Client.Net/main/img/fiix_logo.png" alt="Fiix CMMS" width="200"/>
</div>

# Fiix CMMS Client — Command Line Testing Tool

[![Build FiixCmms.Client.Cli](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-cli.yml/badge.svg)](https://github.com/Screaminlean/FiixCmms.Client.Net/actions/workflows/build-cli.yml)

A command-line tool for testing and demonstrating the Fiix CMMS .NET Client library.
Verified against the live Fiix CMMS sandbox.

> **Disclaimer:** This is an independent, community-built project. I am not affiliated with, employed by, or sponsored by [Fiix Software](https://www.fiixsoftware.com/) or [Rockwell Automation](https://www.rockwellautomation.com/). I receive no compensation of any kind for this project. I simply use Fiix at my workplace and built this library to make .NET integration easier for others in the same position. Fiix and Rockwell Automation are trademarks of their respective owners.

## Purpose

- Test Fiix CMMS API credentials
- Run CRUD, RPC, and Batch operations against a real Fiix instance or the included mock API
- Validate the .NET client implementation
- Learn by example

## Configuration

### Option 1: appsettings.local.json (Recommended for live testing)

Create `appsettings.local.json` in the project directory with your credentials:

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

> ⚠️ This file is in `.gitignore` and will NOT be committed.

### Option 2: Environment Variables

```
FiixCmms__BaseUri
FiixCmms__AppKey
FiixCmms__AccessKey
FiixCmms__SecretKey
```

---

## Local Development (No Fiix Account Required)

A mock API is included in the repo that simulates the Fiix JSON-RPC endpoint with in-memory data.
The CLI's `appsettings.json` already points at it by default (`http://localhost:5100/api/`).

**Terminal 1 — start the mock:**
```bash
dotnet run --project ../FiixCmms.MockApi
```

**Terminal 2 — run any command:**
```bash
dotnet run -- test-auth
dotnet run -- crud
dotnet run -- find Asset
dotnet run -- rpc
dotnet run -- batch find
```

All commands work identically against the mock and the live API.
See [`../FiixCmms.MockApi/README.md`](../FiixCmms.MockApi/README.md) for mock details and known differences.

---

## Usage

Run all commands from the `FiixCmms.Client.Cli` project directory with `dotnet run -- <command>`.

### Test Connection
```bash
dotnet run -- test-auth
```

Verifies credentials and prints the total number of assets found.

### Complete CRUD Example
```bash
dotnet run -- crud
```

Runs the full CRUD workflow matching the official Fiix Java examples:
1. Find the "Locations" asset category
2. Create an asset assigned to that category
3. Find a country by short name
4. Update the asset
5. Find the asset by ID
6. List all location assets
7. Delete the asset

### Find Operations

```bash
# Find first 10 assets
dotnet run -- find Asset

# Find a specific asset by ID
dotnet run -- find Asset 12345

# Find a specific work order by ID
dotnet run -- find WorkOrder 67890

# Find all users
dotnet run -- find User
```

> Supported entity types: `Asset`, `WorkOrder`, `User`

### Remove

```bash
dotnet run -- remove Asset 12345
```

Prompts for confirmation (`yes/no`) before deleting. ⚠️ Permanently deletes the entity.

### RPC Operations

```bash
# Run basic RPC examples (ping, timezone, sites)
dotnet run -- rpc

# Test server connectivity
dotnet run -- rpc ping

# Get server timezone
dotnet run -- rpc timezone

# Get accessible sites
dotnet run -- rpc sites

# Custom fields RPC example
dotnet run -- rpc custom-fields

# Test all 18 documented RPC methods
dotnet run -- rpc comprehensive
dotnet run -- rpc comp         # alias
```

> **Live sandbox note:** `rpc timezone` and `rpc sites` may return `Unknown action null`
> on some Fiix sandbox tiers. This is an instance/plan limitation, not a client bug.
> Both work correctly against the mock API.

### Batch Operations

```bash
# Run all batch examples
dotnet run -- batch

# Batch find (Asset, WorkOrder, User in one request)
dotnet run -- batch find

# Batch add multiple assets atomically (requires a valid site ID)
dotnet run -- batch add <site-id>

# Mixed batch: find Asset + WorkOrder + User in one request
dotnet run -- batch mixed
```

> **Live sandbox note:** `batch add` requires a real `intSiteID` from your instance.
> Use `dotnet run -- find Asset` first to find a valid ID, then pass it as `<site-id>`.
> Against the mock, ID `20` (Main Plant) is always valid.

### Diagnostics

```bash
dotnet run -- diagnostics
```

Runs serialization tests to verify the JSON payload matches Fiix API expectations.

### Help

```bash
dotnet run -- help
```

---

## Available Commands

| Command | Description |
|---------|-------------|
| `test-auth` | Test authentication and connection |
| `crud` | Complete CRUD workflow (matching official Java examples) |
| `find <type> [id]` | Find entities by type. Types: `Asset`, `WorkOrder`, `User`. Omit ID to list first 10. |
| `remove <type> <id>` | Remove entity by ID (prompts for confirmation) |
| `rpc` | Run basic RPC examples (ping, timezone, sites) |
| `rpc ping` | Test server connectivity |
| `rpc timezone` | Get server timezone ⚠️ may be plan-limited on live sandbox |
| `rpc sites` | Get accessible sites ⚠️ may be plan-limited on live sandbox |
| `rpc custom-fields` | Custom fields RPC example |
| `rpc comprehensive` | Test all 18 documented RPC methods |
| `batch` | Run all batch examples |
| `batch find` | Batch find multiple entity types in one request |
| `batch add <site-id>` | Batch create 3 assets atomically (requires a valid site ID) |
| `batch mixed` | Mixed batch find (Asset + WorkOrder + User) |
| `diagnostics` | Run serialization diagnostics |
| `help` | Show help |

> **Note:** `add` and `change` as standalone commands are not yet implemented. Use `crud` to see full add/change examples.

---

## Building

```bash
# Build
dotnet build

# Run directly
dotnet run -- <command>

# Build release and run the binary
dotnet build -c Release
./bin/Release/net10.0/FiixCmms.Client.Cli test-auth
```

---

## Security Notes

- **Never commit credentials** to source control
- Use `appsettings.local.json` for local testing (it's in `.gitignore`)
- Use environment variables in CI/CD pipelines
- Always use a **sandbox instance** for testing, not production

---

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Configuration not found | Ensure `appsettings.local.json` exists with valid credentials, or set environment variables |
| Connection failed | Verify `BaseUri` is correct (must end with `/api/`) and you have network access |
| Authentication failed | Check `AppKey`, `AccessKey`, and `SecretKey` are correct and still active |
| Permission denied | Ensure your API key has the required permissions — check with your Fiix administrator |
| `rpc timezone` / `rpc sites` returns unknown action | This RPC is not available on your sandbox tier — expected behaviour |
| `batch add` fails on live API | Provide a valid `intSiteID` from your instance (run `find Asset` to discover one) |

---

## Extending

To add a new example command:

1. Create a new file in `Examples/`
2. Add a `case` in `Program.cs`

```csharp
// Examples/MyExample.cs
public static class MyExample
{
	public static async Task RunAsync(FiixCmmsSettings settings)
	{
		var credentials = new BasicCredentials(settings.AppKey, settings.AccessKey, settings.SecretKey);
		var client = new FiixCmmsClient(credentials, settings.BaseUri);
		// ...
	}
}

// Program.cs — add inside the switch block
case "my-command":
	await MyExample.RunAsync(settings);
	break;
```

---

## Related

- [`../FiixCmms.MockApi/README.md`](../FiixCmms.MockApi/README.md) — Local mock API for testing without real credentials
- [`../FiixCmms.Client/README.md`](../FiixCmms.Client/README.md) — Library documentation
- [`../README.md`](../README.md) — Repository overview
- [Official Fiix API Documentation](https://fiixlabs.github.io/api-documentation/)

## Contributing

See [CONTRIBUTING.md](../CONTRIBUTING.md) for branch conventions, code style, and the PR checklist.

## Changelog

See [CHANGELOG.md](../CHANGELOG.md) for release history.

## License

This project is licensed under the **Apache License 2.0**. See the [LICENSE](../LICENSE) file for the full text.
