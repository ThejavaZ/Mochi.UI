# Mochi.CLI

Command-line interface for the Mochi UI framework.

## Commands

| Command | Description |
|---------|-------------|
| `mochi version` | Show Mochi version |
| `mochi doctor` | Diagnose your environment |
| `mochi create <name>` | Create a new project |
| `mochi run` | Run the current project |
| `mochi build` | Build the current project |
| `mochi test` | Run tests |

## Usage

```bash
# Create a project
mochi create MyApp --template counter

# Run it
cd MyApp
mochi run

# Check your environment
mochi doctor

# Build for production
mochi build --configuration Release
```

## Templates

| Template | Description |
|----------|-------------|
| `minimal` | Empty application |
| `counter` | Reactive state demo |
| `dashboard` | Scaffold with navigation |

## Installation

```bash
dotnet tool install --global Mochi.CLI
```
