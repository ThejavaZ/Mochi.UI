# ADR-0019: Application Architecture Standard

## Status

Proposed

## Context

Mochi.UI is a declarative UI framework for .NET whose current generated
project uses a small, flat structure:

```text
Program.cs · MainWindow.cs · Routes.cs
Pages/ · Components/ · ViewModels/ · Models/ · Services/ · Assets/
```

That structure is ideal for small applications, prototypes and samples. It
becomes hard to maintain in ERP-like applications such as SAFCLIENT, where a
single `Pages/` folder can accumulate dozens of screens and where domain,
presentation and infrastructure concerns need a clear boundary.

The team also builds backend applications with Laranet, whose `new` command
supports multiple templates, layouts, database providers and package sets
(`--template`, `--layout`, `--with`, `--dry-run`). Mochi should offer a
comparable developer experience, but adapted to client-side declarative UI.

The goal is **progressive architecture**: a calculator must not require twenty
folders, while an ERP must be able to grow by feature without fighting the
framework.

## Decision

Adopt **MVVM + Feature-Based Architecture + Optional Clean Architecture** as
the Mochi Architecture Standard.

### 1. Architecture presets

`mochi new` gains `-a, --architecture <preset>`:

| Preset | Intended use | Generated structure |
|--------|--------------|---------------------|
| `simple` (default) | Samples, prototypes, small apps | Current flat structure |
| `feature-based` | Medium/large client apps | `Features/`, shared `Components/`, `Core/`, `Infrastructure/`, `Configuration/` |
| `clean` | Enterprise apps with strict boundaries | Feature-based + `Core/Interfaces`, `Core/Results`, `Infrastructure/Api`, strict dependency rules |

```bash
mochi new MyApp
mochi new SAFCLIENT --architecture feature-based
mochi new SAFCLIENT --architecture clean
```

### 2. Feature-based layout

```text
SAFCLIENT/
├── Components/
│   ├── Layouts/          # AuthLayout, MainLayout
│   ├── Shared/           # Topbar, Sidebar, Footer
│   └── UI/               # ConfirmDialog, EmptyState, LoadingIndicator
├── Features/
│   ├── Auth/
│   │   ├── Pages/
│   │   ├── ViewModels/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Components/
│   ├── Assets/
│   ├── Clients/
│   ├── Users/
│   ├── Departments/
│   └── Maintenance/
├── Core/
│   ├── Models/
│   ├── Interfaces/
│   ├── Services/
│   ├── Results/
│   └── Exceptions/
├── Infrastructure/
│   ├── Api/
│   ├── Database/
│   ├── Storage/
│   └── Services/
├── Configuration/
│   ├── DependencyInjection.cs
│   └── AppSettings.cs
├── Assets/
│   ├── Images/
│   ├── Icons/
│   ├── Fonts/
│   ├── Themes/
│   └── Localization/
├── Program.cs
├── MainWindow.cs
└── Routes.cs
```

### 3. Responsibilities

| Folder | Responsibility |
|--------|----------------|
| `Components/Layouts` | Page shells and chrome composition |
| `Components/Shared` | Visual components reused across features |
| `Components/UI` | Generic UI primitives and feedback widgets |
| `Features/<Name>/Pages` | Screens belonging to one feature |
| `Features/<Name>/ViewModels` | Presentation state, commands and bindings |
| `Features/<Name>/Models` | Feature-specific models |
| `Features/<Name>/Services` | Use cases for that feature |
| `Features/<Name>/Components` | Feature-private visual components |
| `Core` | Shared contracts, domain models and results |
| `Infrastructure` | Technical implementations: API clients, storage, external services |
| `Configuration` | Explicit service registration and settings |
| `Assets` | Application resources (ADR-0016) |

`Core` is not a miscellaneous bucket. It contains contracts and shared domain
concepts only.

### 4. Dependency rules

In `simple`, all dependencies are allowed (pragmatic MVP).

In `feature-based`:

```text
Pages → ViewModels → Feature Services → Core
Infrastructure → Core
Components → Widgets / ViewModels
```

In `clean`, the additional rule is strict:

```text
Presentation must not reference Infrastructure directly.
Infrastructure implements Core contracts and is registered in Configuration.
```

`mochi doctor` and `mochi analyze` should report architecture violations only
for `feature-based` and `clean` presets, never for `simple`.

### 5. Architecture-aware CLI behavior

Generators must read the architecture from the generated project metadata
(for example a `<MochiArchitecture>` MSBuild property) and adapt paths:

| Command | `simple` | `feature-based` / `clean` |
|---------|----------|---------------------------|
| `make:page Home` | `Pages/Home.cs` | `Features/Home/Pages/HomePage.cs` |
| `make:page AssetsPage -f Assets` | `Pages/AssetsPage.cs` | `Features/Assets/Pages/AssetsPage.cs` |
| `make:viewmodel AssetsViewModel -f Assets` | `ViewModels/AssetsViewModel.cs` | `Features/Assets/ViewModels/AssetsViewModel.cs` |
| `make:model Asset -f Assets` | `Models/Asset.cs` | `Features/Assets/Models/Asset.cs` or `Core/Models` when `--shared` |
| `make:service AssetsService -f Assets` | `Services/AssetsService.cs` | `Features/Assets/Services/AssetsService.cs` |
| `make:request CreateAssetRequest -f Assets` | `Models/CreateAssetRequest.cs` | `Features/Assets/Models/CreateAssetRequest.cs` |
| `make:all Asset -f Assets` | Page + VM + Model in global folders | All three inside `Features/Assets/` |

When `-f, --feature <name>` is omitted in a feature-based project, the CLI
derives the feature from the widget name where possible (`AssetsPage` →
`Assets`) and otherwise asks for `--feature` or fails with a clear English
hint.

`Routes.cs` follows the same convention:

```csharp
NavigationService.Register<AssetsPage>("/assets");
```

### 6. Optional Laranet-like creation flags

To keep `mochi new` familiar without copying backend concepts:

```bash
mochi new SAFCLIENT \
  --architecture feature-based \
  --sln \
  --with mvvm,navigation,forms,hotreload \
  --dry-run
```

- `--with` accepts Mochi UI capabilities only: `mvvm`, `navigation`,
  `animation`, `forms`, `hotreload`, `themes`, `localization`.
- `--dry-run` prints the planned file tree without writing.
- `--sln`, `-o`, `-n`, `-t`, `--theme` remain unchanged (ADR-0015, ADR-0018).

Backend options such as `--database`, `--docker` or EF Core templates are
explicitly rejected.

### 7. Popular framework inspiration

| Framework | Idea adopted by Mochi |
|-----------|-----------------------|
| **Flutter** | Feature folders with presentation/domain/data separation; component composition |
| **Angular** | `Features/`, `Core/`, `Shared/` convention and clear module boundaries |
| **Vue / Nuxt** | `Components/UI`, `Pages`, composable hooks (`Use*`), light default structure |
| **Astro** | `Layouts` distinct from `Pages` and `Components` |
| **Next.js** | Route conventions derived from page/feature names (`Routes.cs`) |
| **WPF / MVVM** | Optional ViewModels, commands and bindings without XAML |
| **Android / Kotlin** | Use cases and repositories as optional infrastructure concerns |

Mochi borrows conventions, not runtime dependencies or file syntax.

### 8. Principles

1. **Simple by default, structured on demand.**
2. **Generate files, not rigid layers.** Empty folders must be avoided unless
   they belong to the chosen preset.
3. **Never force Clean Architecture for small apps.**
4. **Commands behave differently per architecture, but with the same flags.**
5. **The UI never talks directly to the database.**
6. **No backend/ORM concepts leak into the UI CLI.**

## Consequences

### Positive

- Small apps stay lightweight; ERP apps scale by feature.
- SAFCLIENT can migrate gradually without renaming `Routes.cs` or `MainWindow`.
- `make:*` commands remain predictable while producing correct paths.
- Mochi gains a clear architectural identity comparable to modern frameworks.

### Negative

- Generators must become architecture-aware, increasing CLI complexity.
- Migration from `simple` to `feature-based` needs a documented path.
- Dependency-rule analysis requires care to avoid false positives.

## Alternatives Considered

1. **Keep only the flat structure** — rejected: does not scale to SAFCLIENT.
2. **Force Clean Architecture for every project** — rejected: excessive for
   small apps and contradicts ADR-0009.
3. **Create separate projects/assemblies by default** — rejected: premature;
   feature folders inside one project are sufficient to start.
4. **Copy Laranet templates verbatim** — rejected: Laranet targets ASP.NET
   Core/EF Core; Mochi targets client UI.

## Exit Criteria

- `mochi new --architecture simple|feature-based|clean` generates the expected
  structure.
- `make:*` commands respect the project architecture and `-f, --feature`.
- `Routes.cs` adapts namespaces and slugs to feature pages.
- `doctor`/`info` report the active architecture.
- E2E tests cover all presets and migration from `simple` to `feature-based`.
