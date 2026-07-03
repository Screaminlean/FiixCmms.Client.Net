# Changelog

All notable changes to this project will be documented in this file.
Format is based on [Keep a Changelog](https://keepachangelog.com/) and follows [Semantic Versioning](https://semver.org/).

## [Unreleased]

---

## [v1.0.1-rc2] - 2026-07-03

### Changed
- Split `build-client.yml` into `build-client-net8.yml` and `build-client-net10.yml` for per-framework build status badges.
- Publish workflow (`publish.yml`) updated: creates a GitHub Release on tag push, attaches `.nupkg` and binary ZIP as release artifacts, switches NuGet publish to `NuGet/login@v1` (OIDC Trusted Publishing), sets up both .NET 8 and .NET 10 SDKs.
- Added `CHANGELOG.md` and `CONTRIBUTING.md` to repository root.
- Added Fiix logo and independence disclaimer to all project READMEs.
- Updated CI/CD & Release documentation across all READMEs and CONTRIBUTING.md.
- Added per-framework build badges to root README status table and client README.
- No client library code changes.

---

## [v1.0.1-rc1] - 2026-07-02

### Added
- **Initial release candidate** for v1.0.1 including:
  - Full client surface for CRUD, RPC, and Batch operations.
  - **HMAC-SHA256 request signing** for secure authentication.
  - **Automatic retry** on HTTP 429 with exponential backoff.
  - Local mock API for development and integration testing.
  - Expanded DTO coverage and JSON converters.
- `IHttpClientFactory` / Microsoft DI support via `AddFiixClient()` extension method.
- `FiixCmmsOptions` strongly-typed configuration object.

### Changed
- Library now targets **net8** and **net10**.
- CI configured to publish NuGet packages via trusted publisher policy.

### Fixed
- Minor serialization bugs for nullable fields.
- Concurrency bug in batch assembly under high throughput.

---

## [Previous Releases]
- See repository tags for historical release notes and prior changelog entries.
