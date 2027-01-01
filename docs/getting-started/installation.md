# Installation

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A code editor (VS Code, Rider, or Visual Studio)

## Install the CLI

```bash
dotnet tool install --global Mochi.CLI
```

Verify installation:

```bash
mochi version
# Mochi CLI 0.1.10
```

## Create a Project

```bash
mochi new MyApp --template counter
cd MyApp
mochi run
```

Create a solution automatically or add the project to an existing solution:

```bash
mochi new MyApp --sln
mochi new MyApp --solution ../Workspace.slnx
```

## Or Add to Existing Project

```bash
dotnet add package Mochi.UI.Core
dotnet add package Mochi.UI.Runtime
dotnet add package Mochi.UI.Controls
dotnet add package Mochi.UI.Hosting.Avalonia
dotnet add package Avalonia.Desktop
```

## Verify Environment

```bash
mochi doctor
```

This checks your .NET SDK, dotnet CLI, and Git installation.
