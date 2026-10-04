#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.EpollRegistration/GsFoundation.EpollRegistration.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 90s "${DOTNET:-dotnet}" runtime/gs-foundation/epoll-registration/bin/tests/"$configuration"/net8.0/GsFoundation.EpollRegistration.Tests.dll
done
