# Changelog

All notable changes to this project are documented in this file.
Format is based on Keep a Changelog and follows Semantic Versioning.

## [Unreleased]

### Added
- Local mock API improvements for faster startup and richer test fixtures.
- Additional DTOs and serialization converters to cover more Fiix response edge cases.
- Improved logging hooks for easier observability in hosted environments.

### Changed
- Target frameworks updated to **net8** and **net10** for broader compatibility.
- CI pipeline now publishes packages to NuGet using the trusted publisher policy.

### Fixed
- Fixed null handling in batch request deserialization.
- Resolved race condition in concurrent HMAC signing under heavy load.

---

## [v1.0.1-rc1] - 2026-07-02

### Added
- **Initial release candidate** for v1.0.1 including:
  - Full client surface for CRUD, RPC, and Batch operations.
  - **HMAC-SHA256 request signing** for secure authentication.
  - **Automatic retry** on HTTP 429 with exponential backoff.
  - Local mock API for development and integration testing.
  - Expanded DTO coverage and JSON converters.

### Changed
- Library now targets **net8** and **net10**.
- CI configured to publish NuGet packages via trusted publisher policy.

### Fixed
- Minor serialization bugs for nullable fields.
- Concurrency bug in batch assembly under high throughput.

---

## [Previous Releases]
- See repository tags for historical release notes and prior changelog entries.
