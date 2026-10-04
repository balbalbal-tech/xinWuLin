#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.AsyncResourceRelease/GsFoundation.AsyncResourceRelease.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 90s "${DOTNET:-dotnet}" runtime/gs-foundation/async-resource-release/bin/tests/"$configuration"/net8.0/GsFoundation.AsyncResourceRelease.Tests.dll
done
