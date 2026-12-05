#!/bin/bash
# Mochi.UI NuGet publish script
# Usage: ./scripts/publish-nuget.sh [--dry-run] [--version 0.2.0]

set -euo pipefail

DRY_RUN=false
VERSION=""
NUGET_API_KEY="${NUGET_API_KEY:-}"

while [[ $# -gt 0 ]]; do
    case $1 in
        --dry-run)
            DRY_RUN=true
            shift
            ;;
        --version)
            VERSION="$2"
            shift 2
            ;;
        *)
            echo "Unknown option: $1"
            exit 1
            ;;
    esac
done

if [[ -z "$NUGET_API_KEY" && "$DRY_RUN" == false ]]; then
    echo "Error: NUGET_API_KEY environment variable is required."
    echo "Usage: NUGET_API_KEY=xxx ./scripts/publish-nuget.sh"
    exit 1
fi

# Projects to publish (in dependency order)
PROJECTS=(
    "src/Mochi.UI.Core"
    "src/Mochi.UI.Runtime"
    "src/Mochi.UI.Controls"
    "src/Mochi.UI.Layout"
    "src/Mochi.UI.Navigation"
    "src/Mochi.UI.MVVM"
    "src/Mochi.UI.Hosting.Avalonia"
    "src/Mochi.CLI"
)

OUTPUT_DIR="./artifacts/nuget"

echo "========================================="
echo "  Mochi.UI NuGet Publish"
echo "========================================="
echo ""
echo "Mode:    $([ "$DRY_RUN" = true ] && echo "DRY RUN" || echo "PUBLISH")"
echo "Version: ${VERSION:-$(grep -o '<Version>[^<]*</Version>' Directory.Build.props | sed 's/<[^>]*>//g')}"
echo "Output:  $OUTPUT_DIR"
echo ""

# Clean output
rm -rf "$OUTPUT_DIR"
mkdir -p "$OUTPUT_DIR"

# Build solution in Release first
echo "Building solution (Release)..."
dotnet build Mochi.slnx --configuration Release --verbosity quiet 2>&1 | tail -3
echo ""

# Pack each project
echo "Packing projects..."
echo ""

for project in "${PROJECTS[@]}"; do
    if [[ ! -d "$project" ]]; then
        echo "  SKIP  $project (not found)"
        continue
    fi

    NAME=$(basename "$project")

    echo -n "  PACK  $NAME ... "

    if [[ -n "$VERSION" ]]; then
        dotnet pack "$project" \
            --configuration Release \
            --output "$OUTPUT_DIR" \
            -p:Version="$VERSION" \
            -p:GeneratePackageOnBuild=true \
            --verbosity quiet 2>&1 | tail -1
    else
        dotnet pack "$project" \
            --configuration Release \
            --output "$OUTPUT_DIR" \
            -p:GeneratePackageOnBuild=true \
            --verbosity quiet 2>&1 | tail -1
    fi

    echo "OK"
done

echo ""
echo "Packages created:"
echo ""

ls -la "$OUTPUT_DIR"/*.nupkg 2>/dev/null | awk '{print "  " $NF}'
echo ""

# Publish or dry run
if [[ "$DRY_RUN" == true ]]; then
    echo "Dry run complete. No packages published."
    echo "To publish, run:"
    echo "  NUGET_API_KEY=xxx ./scripts/publish-nuget.sh"
else
    echo "Publishing to NuGet..."
    echo ""

    for nupkg in "$OUTPUT_DIR"/*.nupkg; do
        if [[ -f "$nupkg" ]]; then
            NAME=$(basename "$nupkg")
            echo -n "  PUSH  $NAME ... "

            dotnet nuget push "$nupkg" \
                --api-key "$NUGET_API_KEY" \
                --source https://api.nuget.org/v3/index.json \
                --skip-duplicate \
                --verbosity quiet 2>&1 | tail -1

            echo "OK"
        fi
    done

    # Publish symbol packages
    for snupkg in "$OUTPUT_DIR"/*.snupkg; do
        if [[ -f "$snupkg" ]]; then
            NAME=$(basename "$snupkg")
            echo -n "  PUSH  $NAME ... "

            dotnet nuget push "$snupkg" \
                --api-key "$NUGET_API_KEY" \
                --source https://api.nuget.org/v3/index.json \
                --skip-duplicate \
                --verbosity quiet 2>&1 | tail -1

            echo "OK"
        fi
    done

    echo ""
    echo "Done! Packages published to NuGet."
fi
