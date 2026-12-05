# GG.UI

Experimental cross-platform declarative UI framework for .NET, inspired by
Flutter and Jetpack Compose. The goal is to make C# UI feel modern, reactive
and free from XAML.

## MVP

This repository currently validates one vertical slice:

- declarative `Widget` values (`Column`, `Text`, `Button`);
- local reactive state with `UseState`;
- an Avalonia desktop host used as a temporary backend;
- no XAML.

Run the sample:

```bash
dotnet run --project samples/Counter
```

The minimal and layout samples demonstrate the first API layers:

```bash
dotnet run --project samples/HelloWorld
dotnet run --project samples/Layout
```

The login sample demonstrates controlled text fields:

```bash
dotnet run --project samples/Login
```

The controls sample demonstrates controlled checkboxes and switches:

```bash
dotnet run --project samples/Controls
```

The advanced inputs sample demonstrates password, select, date and time
controls:

```bash
dotnet run --project samples/AdvancedInputs
```

The native input probe isolates Avalonia keyboard input from Mochi's runtime:

```bash
dotnet run --project samples/NativeInputProbe
```

Applications can select a theme without knowing about Avalonia:

```csharp
MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<App>();
```

The layout engine foundation is based on framework-owned geometry and
constraints. It is currently being introduced incrementally and does not yet
replace Avalonia's layout pass.

Try the constraints playground:

```bash
dotnet run --project samples/LayoutConstraints
```

For dark mode:

```csharp
MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<App>();
```

The reconciliation sample demonstrates dynamic children and stable keys:

```bash
dotnet run --project samples/Reconciliation
```

Run the automated tests:

```bash
dotnet test Mochi.slnx
```

Avalonia is intentionally isolated in `Mochi.UI.Hosting.Avalonia` and is
temporary. It will be replaced by GG.UI's own renderer after the runtime API is
validated. The public name and namespaces remain provisional during the MVP.
