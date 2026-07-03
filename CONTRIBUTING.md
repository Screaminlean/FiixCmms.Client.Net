# Contributing

Thanks for your interest in contributing to FiixCmms.Client.Net. Below are project-specific guidelines and the current release/publishing workflow.

## Code of Conduct
Follow the Contributor Covenant Code of Conduct: be respectful, inclusive, and constructive.

## How to contribute
1. Fork the repository and create a feature branch:
   - git checkout -b feat/short-description
2. Keep commits small and focused.
3. Run tests and linters locally before opening a PR.
4. Open a Pull Request against main with a clear description and testing steps.

## Branching and PRs
- **main**: stable production branch.
- Use descriptive branch names: feat/, fix/, chore/, docs/.
- PRs should include:
  - Summary of changes.
  - Motivation and context.
  - How to test the change.
  - Any breaking changes clearly called out.

## Code style and conventions
- Target **net8** and **net10** for library projects.
- Public APIs are **async-only**.
- Use nullable reference types and prefer `record` for DTOs where appropriate.
- Use `System.Text.Json` for serialization; add converters in JsonConverters folder.
- Run `dotnet format` and `dotnet build` before committing.

## Tests
- Add unit tests for new features and bug fixes.
- Use the mock API for integration-style tests to avoid hitting the real Fiix tenant.
- Test commands:
  - dotnet test
  - dotnet test --filter Category=Integration

## Mock API and local development
- To run the mock API:
  - dotnet build
  - dotnet run --project src/FiixCmms.MockApi
- Point the client to http://localhost:PORT in test configuration.

## CI and publishing
- The publish workflow (`.github/workflows/publish.yml`) runs on every `v*` tag push.
- It builds for **net8** and **net10**, packs the NuGet package, creates a **GitHub Release** with the `.nupkg` and binary ZIP attached, then publishes to NuGet.org via **OIDC Trusted Publishing** (`NuGet/login@v1`) — no API key stored in secrets.
- Do not modify the publishing workflow unless you understand the trusted publisher configuration.
- Release tagging process:
  - Update `CHANGELOG.md` with the new release section and date.
  - Bump `<Version>` in `FiixCmms.Client/FiixCmms.Client.csproj`.
  - Commit and push, then create and push the tag:
    ```
    git tag v1.0.1-rc1
    git push origin v1.0.1-rc1
    ```
  - The workflow creates the GitHub Release and attaches artifacts automatically.

## Security
- Do not commit secrets or credentials. Use environment variables or GitHub Secrets for CI.
- If you discover a security vulnerability, open a private issue or contact the maintainer.

## PR checklist
- Title prefixed with type (feat/fix/docs).
- Description: what, why, how to test.
- Tests: unit/integration added or updated.
- Docs: README or CHANGELOG updated if applicable.
- CI: green build.

## Getting help
- Open an issue for questions or feature requests.
- For quick clarifications, mention the maintainer in the issue.
