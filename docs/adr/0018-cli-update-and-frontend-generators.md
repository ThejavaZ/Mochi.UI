# ADR-0018: CLI Update and Frontend Generators

## Status

Accepted

## Context

Mochi.CLI is evolving into a Bun-like developer toolkit. After reviewing the
current command tree and comparing the frontend-relevant subset of Laranet's
commands, three gaps stand out:

1. There is no `mochi update` command to align Mochi.UI package versions.
2. Frontend applications consuming APIs need request models with validation,
   enums, configuration and route inspection.
3. Several existing options are inconsistent across commands (notably
   `mochi new` lacks `-o, --output`, and `make:resource` lacks `-o`).

Backend-only Laranet commands (EF Core migrations, DbContext, repositories,
controllers, middleware, CRUD endpoints, admin, mail, multitenancy) are
intentionally out of scope for Mochi.UI.

## Decision

### 1. `mochi update`

Align every `Mochi.UI.*` package reference to the installed CLI's version
(obtained dynamically from assembly metadata):

```bash
mochi update
mochi update --dry-run
mochi update --tool
mochi update --all
```

- Default scope: `Mochi.UI.*` only.
- Never modifies third-party packages unless `--all` is passed explicitly.
- `--all` uses `dotnet list package --outdated` and reports every change before
  applying it.
- `--tool` suggests or runs `dotnet tool update --global Mochi.CLI`.
- Supports `-p, --project`.
- Never publishes or tags anything.

### 2. Frontend generators (Laranet-inspired, no separate DTO generator)

A single request model replaces the separate DTO idea:

```bash
mochi make:request CreateStudentRequest
mochi make:enum Shift
mochi make:config ApiOptions
mochi routes
```

- `make:request` (`mreq`) generates a typed request record plus a
  `Mochi.UI.MVVM.Validator` definition, directly usable with `FormController`.
- `make:enum` (`me`) generates a C# enum.
- `make:config` (`mcfg`) generates strongly typed options and an explicit
  `Component.Services.AddSingleton(...)` snippet.
- `routes` lists registrations from `Routes.cs` and navigable page components.
- `make:strings` is added as an alias for the localization generator;
  `make:resource` keeps its current `.resx` meaning for compatibility.

### 3. Option consistency

- `new`/`create` gains `-o, --output <directory>` — parent directory for the
  generated project. `--sln` creates the solution beside the generated project.
- All `make:*` commands accept `-o, --output`.
- Project-scoped commands accept `-p, --project` so they work outside the
  project directory.
- `publish` description is corrected to "Pack Mochi.UI packages": actual NuGet
  publication happens through GitHub Actions OIDC only.
- All errors and help remain in English (en-US culture).

### 4. Explicit exclusions

The following Laranet commands are rejected for Mochi.UI:

```text
make:controller, make:middleware, make:entity, make:repository,
make:dbcontext, make:migration, migrate, migrate:fresh, make:crud,
make:mail, install:*, admin:*
```

They belong to server-side ASP.NET Core / EF Core applications.

## Consequences

### Positive

- Frequent version upgrades become a single, predictable command.
- API-driven frontend forms have a direct request+validation generator.
- Command options behave consistently across generators and inspectors.
- No server-side concepts leak into the UI framework CLI.

### Negative

- `mochi update` must be conservative to avoid breaking pinned dependencies.
- Request validation templates must stay aligned with `Mochi.UI.MVVM.Validator`
  and `FormController`.

## Alternatives Considered

1. **Port all Laranet commands** — rejected: most are backend/EF-specific.
2. **Generate separate DTO and request classes** — rejected: request records
   already cover frontend payloads and validation without duplication.
3. **Update all NuGet packages by default** — rejected: silent third-party
   upgrades are risky; `--all` is explicit.

## Exit Criteria

`mochi update`, `make:request`, `make:enum`, `make:config`, `routes`, and
`-o`/`-p` consistency are implemented with E2E tests, English help and updated
documentation.
