# ADR-0015: CLI Solution Workflow and Command Ergonomics

## Status

Accepted

## Context

The intended workflow includes commands such as:

```bash
mochi new MyApp --sln
mochi new MyApp --solution MyWorkspace.slnx
```

The current CLI creates a project, but it does not yet provide an explicit
solution workflow option. A malformed terminal input such as
`--slnochi` is also easy to produce when commands are pasted or concatenated;
the CLI should respond with clear English diagnostics instead of appearing to
do nothing.

`MyApp` also shows that generated applications need a coherent structure:
`Program.cs`, `MainWindow.cs`, `Pages/`, `Components/`, `ViewModels/`, `Models/`
and a generated route table should work together.

## Decision

Adopt explicit, discoverable solution options:

1. `mochi new <name>` creates a standalone project by default.
2. `mochi new <name> --sln` creates `<name>.slnx` beside the project and adds
   the project to it.
3. `mochi new <name> --solution <path>` adds the project to an existing
   `.slnx`/`.sln`, without creating or overwriting the solution.
4. `--sln` and `--solution <path>` are mutually exclusive.
5. The command must report the created project, solution action and next
   commands in English.
6. Unknown or concatenated options must return exit code `1`, show the
   offending token and include a short correction example.
7. `mochi doctor` and `mochi info` should report the detected solution and
   project relationship.

The CLI must use `dotnet sln` or the supported solution format rather than
editing solution files with fragile text replacement.

## Consequences

### Positive

- `mochi new MyApp --sln` becomes a complete workspace bootstrap.
- Existing enterprise solutions remain under explicit developer control.
- Errors are actionable for copy/paste-heavy workflows.

### Negative

- The CLI must detect solution format and validate paths.
- E2E tests must cover standalone, new-solution and existing-solution flows.

## Alternatives Considered

1. **Always create a solution** — rejected: minimal projects should stay
   minimal and existing repositories should not receive unexpected files.
2. **Infer a nearby solution silently** — rejected: implicit project movement
   is dangerous in enterprise repositories.
3. **Support only `dotnet new` semantics** — rejected: Mochi needs to own the
   project-to-solution developer experience.

## Exit Criteria

The three solution flows, mutual-exclusion validation, malformed-option
diagnostics and generated project structure are covered by CLI E2E tests.
✅ Implemented with `--sln`, `--solution <path>` and solution E2E coverage.
