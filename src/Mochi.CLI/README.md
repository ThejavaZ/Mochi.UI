# Mochi.CLI

Command-line interface for the Mochi UI framework.

The `mochi` tool helps you create, run, build, test, and manage Mochi applications.

## Installation

```bash
dotnet tool install --global Mochi.CLI
```

## Commands

### Project Creation

#### mochi new / mochi create

Create a new Mochi project:

```bash
mochi new MyApp
mochi new MyApp --template counter
mochi create MyApp --template dashboard
```

Choose an architecture preset:

```bash
mochi new MyApp -a simple
mochi new SAFCLIENT -a feature-based --sln
mochi new EnterpriseApp -a clean --with mvvm,forms,navigation
mochi new PreviewApp --dry-run
```

Create a solution with the project or join an existing one:

```bash
mochi new MyApp --sln
mochi new MyApp --solution ../Workspace.slnx
```

`--sln` and `--solution` are mutually exclusive. Unknown options return a
non-zero exit code with an English correction hint.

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
├── Program.cs
├── MainWindow.cs
├── Routes.cs
├── Pages/
├── Components/
├── ViewModels/
└── Models/
```

---

### Development

#### mochi run

Run the current project:

```bash
mochi run
```

Automatically finds the `.csproj` in the current directory or parent directories.

#### mochi dev

Run with hot reload:

```bash
mochi dev
mochi dev --project samples/Counter/Counter.csproj
```

- Watches for `.cs` file changes
- Rebuilds incrementally
- Applies .NET Hot Reload when possible
- Restarts when hot reload can't handle the change

#### mochi build

Build the project:

```bash
mochi build
mochi build --configuration Release
```

#### mochi test

Run tests:

```bash
mochi test
```

#### mochi clean

Clean build artifacts:

```bash
mochi clean
```

Removes all `bin/` and `obj/` directories.

---

### Dependencies

#### mochi add

Add a NuGet package:

```bash
mochi add Mochi.UI.MVVM
mochi add SomePackage --version 2.0.0
```

#### mochi remove

Remove a NuGet package:

```bash
mochi remove SomePackage
```

---

### Code Generation

#### mochi make:component

Generate a reusable component:

```bash
mochi make:component UserCard
```

Creates `Components/UserCard.cs`.

#### mochi make:page

Generate a page component:

```bash
mochi make:page Dashboard
```

Creates `Pages/Dashboard.cs`.

#### mochi make:viewmodel

Generate a ViewModel:

```bash
mochi make:viewmodel LoginViewModel
```

Creates `ViewModels/LoginViewModel.cs`.

#### mochi make:service

Generate an API or application service:

```bash
mochi make:service ApiService
mochi make:service AuthService --output Services/Auth --interface
```

Creates `Services/ApiService.cs`. Registration is explicit via
`Component.Services`.

#### mochi make:resource

Create a localization resource:

```bash
mochi make:resource Strings
```

Creates `Assets/Localization/Strings.resx`.

#### mochi make:request / make:enum / make:config

```bash
mochi make:request CreateStudentRequest
mochi make:enum Shift --values Morning,Afternoon --flags
mochi make:config ApiOptions
```

### Inspection and maintenance

```bash
mochi routes   # list registered navigation routes
mochi assets   # validate asset files and references
mochi info     # show project, solution, packages, assets and services
mochi update   # align Mochi.UI.* packages to the current CLI version
mochi update --dry-run   # preview changes
mochi update --tool      # also update the global Mochi.CLI tool
mochi update --all       # explicit opt-in: update all outdated NuGet packages
```

Project-scoped commands accept `-p, --project`, and generators accept
`--dry-run` and `-f, --feature` when using feature-based or clean layouts.

---

### Quality

#### mochi analyze

Run code analysis:

```bash
mochi analyze
```

#### mochi format

Format code with `dotnet format`:

```bash
mochi format
```

---

### Publishing

#### mochi publish

Pack NuGet packages:

```bash
mochi publish --dry-run   # Pack only, show packages
mochi publish             # Pack and show publish command
```

---

### Environment

#### mochi version

Show version:

```bash
mochi version
# Mochi CLI 0.1.0
# .NET 10.0.15
```

#### mochi doctor

Diagnose environment:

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

---

## Full Command Reference

| Command | Description |
|---------|-------------|
| `mochi new <name>` | Create project (alias for create) |
| `mochi create <name>` | Create project |
| `mochi run` | Run project |
| `mochi dev` | Run with hot reload |
| `mochi build` | Build project |
| `mochi test` | Run tests |
| `mochi clean` | Clean bin/obj |
| `mochi add <pkg>` | Add NuGet dependency |
| `mochi remove <pkg>` | Remove NuGet dependency |
| `mochi make:component <name>` | Generate component |
| `mochi make:page <name>` | Generate page |
| `mochi make:viewmodel <name>` | Generate ViewModel |
| `mochi analyze` | Code analysis |
| `mochi format` | Format code |
| `mochi publish` | Pack for NuGet |
| `mochi doctor` | Diagnose environment |
| `mochi version` | Show version |
