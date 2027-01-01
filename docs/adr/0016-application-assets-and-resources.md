# ADR-0016: Application Assets and Resources

## Status

Accepted

## Context

Mochi applications need a consistent place for application-owned resources:
images, icons, fonts, themes and localized strings. These resources must be
available to the application without coupling `Mochi.UI.Core` or the layout
engine to Avalonia, the filesystem or a specific deployment model.

The current `Image` widget accepts a string source and text styles accept font
configuration, but there is no project convention or asset-resolution
contract. Without one, applications tend to scatter files beside source code
and fail to copy them to the output directory.

## Decision

Use an application-owned `Assets/` directory with predictable subdirectories:

```text
MyApp/
├── Assets/
│   ├── Images/
│   ├── Icons/
│   ├── Fonts/
│   ├── Themes/
│   └── Localization/
│       ├── Strings.resx
│       └── Strings.es.resx
├── Components/
├── Pages/
├── Services/
├── ViewModels/
└── Models/
```

1. MSBuild copies `Assets/**/*` to the application output directory.
2. `Mochi.UI.Core` exposes resource-neutral identifiers only. It must not
   reference Avalonia or `System.IO` for normal widget operation.
3. The host resolves application assets through an `AssetResolver` boundary.
   The first Avalonia implementation resolves relative paths from the
   application output directory.
4. `Image("Assets/Images/logo.png")` remains valid and receives the same
   resolver treatment as future SVG or media widgets.
5. Fonts are registered by the host and referenced by logical family name:

```csharp
MochiApplication.Create()
    .UseFont("Assets/Fonts/Inter-Regular.ttf");
```

6. Localization uses standard .NET `.resx` resources. Mochi does not invent a
   second string-file format. Applications may expose generated strongly typed
   resource accessors:

```csharp
Text(Resources.WelcomeTitle);
```

7. Built-in `IconKind` values remain available for framework icons. Application
   artwork uses asset paths; a dedicated `SvgIcon` widget can be added later
   without changing the asset contract.
8. `mochi assets` validates missing files, duplicate logical names and
   unsupported resource paths.

## Consequences

### Positive

- Applications have a discoverable resource convention.
- Core and Layout remain renderer-independent.
- Fonts and images work in development, publish output and packaged apps.
- Existing `.resx` tooling and localization workflows remain compatible.

### Negative

- Hosts must implement asset resolution.
- Relative paths require validation to prevent accidental access outside the
  application asset root.
- Library-provided assets require a later NuGet `buildTransitive` convention.

## Alternatives Considered

1. **Put assets in `Mochi.UI.Core`** — rejected: framework resources and
   application resources have different ownership and deployment lifecycles.
2. **Use only absolute filesystem paths** — rejected: breaks publish,
   packaging and cross-platform deployment.
3. **Create a custom JSON localization format** — rejected: `.resx` already
   provides tooling, culture fallback and generated accessors.

## Exit Criteria

The generated project contains `Assets/`, assets are copied to output,
`AssetResolver` is used by the host, font registration works, and CLI asset
validation has regression coverage.
