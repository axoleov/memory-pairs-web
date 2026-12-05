#!/usr/bin/env bash
# Build and run the web build locally.
set -euo pipefail
cd "$(dirname "$0")"
exec dotnet run --project src/MemoryPairs.Web "$@"
