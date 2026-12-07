# Mochi.CLI

Command-line interface for the Mochi UI framework.

The `mochi` tool helps you create, run, build, and test Mochi applications.

## Installation

```bash
dotnet tool install --global Mochi.CLI
```

## Commands

### mochi version

Show the Mochi CLI version:

```bash
mochi version
# Mochi CLI 0.1.0
# .NET 10.0.15
```

### mochi doctor

Diagnose your development environment:

```bash
mochi doctor
```

Output:
```text
  Mochi Environment Check
  =======================

  [  OK] .NET SDK        10.0.15
  [  OK] dotnet CLI      10.0.404
  [  OK] Git             2.43.0

  3 passed, 0 failed.
```

### mochi create

Create a new Mochi project:

```bash
mochi create MyApp
mochi create MyApp --template counter
mochi create MyApp --template dashboard
```

**Templates:**

| Template | Description |
|----------|-------------|
| `minimal` | Empty application |
| `counter` | Reactive state demo |
| `dashboard` | Scaffold with navigation |

Generated structure:
```text
MyApp/
├── MyApp.csproj
└── Program.cs
```

### mochi run

Run the current project:

```bash
mochi run
```

Automatically finds the `.csproj` in the current directory or parent directories.

### mochi dev

Run with hot reload:

```bash
mochi dev
mochi dev --project samples/Counter/Counter.csproj
```

- Watches for `.cs` file changes
- Rebuilds incrementally
- Applies .NET Hot Reload when possible
- Restarts when hot reload can't handle the change

### mochi build

Build the project:

```bash
mochi build
mochi build --configuration Release
```

### mochi test

Run tests:

```bash
mochi test
```

Finds the solution file and runs `dotnet test`.

## Project Structure

```bash
MyApp/
├── MyApp.csproj        # Project file
├── Program.cs          # Entry point
├── Pages/              # Page components
├── Components/         # Reusable components
├── Assets/             # Images, fonts
└── Themes/             # Custom themes
```

## Dependencies

None. This is a standalone CLI tool.
