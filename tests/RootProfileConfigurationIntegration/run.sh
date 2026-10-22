#!/bin/bash
# Run only after the parent grants the shared build slot. All runtime inputs are explicit.
set -u
ulimit -c 0
if [ "$#" -ne 4 ]; then
  echo 'Usage: DOTNET_BIN=/path/to/dotnet EVIDENCE_DIR=/path/to/evidence [SOURCE_ROOT=/path/to/integration] run.sh unique-label maps_s.pak readonly-synthetic-fixture-directory fresh-private-output' >&2
  exit 2
fi
label=$1; maps=$2; fixture=$3; private=$4
case "$label" in *[!a-zA-Z0-9_-]*|'') exit 2;; esac
P=$(cd "$(dirname "$0")" && pwd)
S=${SOURCE_ROOT:-$(cd "$P/../.." && pwd)}
E=${EVIDENCE_DIR:?explicit-EVIDENCE_DIR-required}
D=${DOTNET_BIN:-$(command -v dotnet || true)}
if [ -z "$D" ] || [ ! -x "$D" ]; then echo 'A .NET 8 SDK must be provided using DOTNET_BIN or PATH.' >&2; exit 2; fi
if [ ! -f "$maps" ] || [ ! -f "$fixture/business-world.json" ] || [ ! -f "$fixture/mobile-bootstrap-save.json" ]; then echo 'Explicit original maps and private generated-fixture input are required.' >&2; exit 2; fi
if [ -e "$private" ]; then echo 'Private output must be a fresh path.' >&2; exit 2; fi
mkdir -p "$E"
"$D" build "$P/RootProfileConfigurationIntegration.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildProjectReferences=false > "$E/$label-build.log" 2>&1
build=$?; echo "$build" > "$E/$label-build.exit"; tail -12 "$E/$label-build.log"
if [ "$build" -ne 0 ]; then exit "$build"; fi
sha256sum "$P/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$P/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" "$P/bin/Debug/net8.0/Jianxia2.Shared.dll" > "$E/$label-assemblies.sha256"
mode=(); if [ "${FAILED_RECOVERY:-0}" = 1 ]; then mode=(--failed-recovery); fi
"$D" "$P/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "${mode[@]}" "$S" "$maps" "$fixture" "$private" > "$E/$label-run.log" 2>&1
run=$?; echo "$run" > "$E/$label-run.exit"; tail -22 "$E/$label-run.log"
# The caller retains the private output location. It is never included in evidence or backup.
exit "$run"
