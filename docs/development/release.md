# Release Process

How to release a new version of Mochi.UI.

## Versioning

Mochi uses [Semantic Versioning](https://semver.org/):

- **Major** (`1.0.0`) — Breaking changes
- **Minor** (`0.2.0`) — New features, backward compatible
- **Patch** (`0.1.1`) — Bug fixes, backward compatible

Current version: `0.1.10`

## Release Steps

### 1. Update CHANGELOG

Add a new section in `CHANGELOG.md`:

```markdown
## [0.1.10] - 2026-12-31

### Added
- New feature summary and release notes are maintained in `CHANGELOG.md`.

### Fixed
- Release workflow uses the tag version for restore, build, test and pack.
```

### 2. Update Version

Update version in `Directory.Build.props`:

```xml
<Version>0.1.10</Version>
```

### 3. Run Tests

```bash
dotnet test Mochi.slnx
```

### 4. Create Tag

```bash
git add .
git commit -m "chore: release v0.1.10"
git tag v0.1.10
git push origin main v0.1.10
```

### 5. GitHub Actions

The `release.yml` workflow automatically:

1. Builds the solution
2. Runs tests
3. Packs NuGet packages
4. Publishes to NuGet.org
5. Creates a GitHub Release

### 6. Verify

- Check [NuGet](https://www.nuget.org/profiles/ThejavaZ)
- Check [GitHub Releases](https://github.com/ThejavaZ/Mochi.UI/releases)

## Manual Release

If GitHub Actions fails:

```bash
# Pack locally
dotnet pack src/Mochi.UI.Core/Mochi.CLI.csproj --configuration Release --output ./artifacts

# Publish (requires API key)
for pkg in ./artifacts/*.nupkg; do
    dotnet nuget push "$pkg" --source https://api.nuget.org/v3/index.json --skip-duplicate
done
```

## Trusted Publishing

Mochi uses NuGet Trusted Publishing via GitHub Actions OIDC.
Configure at [nuget.org](https://www.nuget.org/manage/trusted-publishing):

```text
Repository: ThejavaZ/Mochi.UI
Workflow: release.yml
```
