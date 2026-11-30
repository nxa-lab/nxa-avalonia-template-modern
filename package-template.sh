#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT="$SCRIPT_DIR/Modern.Avalonia.Template/Packaging/Nxa.Avalonia.Modern.Packaging.csproj"

echo "Cleaning previous package..."
rm -rf "$SCRIPT_DIR/Modern.Avalonia.Template/Packaging/bin"
rm -rf "$SCRIPT_DIR/Modern.Avalonia.Template/Packaging/obj"

echo "Packing template..."
dotnet pack "$PROJECT" -c Release

echo
echo "Package created:"
find "$SCRIPT_DIR/Modern.Avalonia.Template/Packaging/bin/Release" \
    -maxdepth 1 -name "*.nupkg" -print

