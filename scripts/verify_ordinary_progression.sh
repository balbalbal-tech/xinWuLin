#!/usr/bin/env bash
set -euo pipefail
# Use a writable, verified .NET8 SDK and already admitted business_lua library.
# No downloads, original GS execution, GUI, or package publication.
if [[ $# -lt 3 || $# -gt 4 ]]; then
  echo "usage: $0 dotnet-executable native-library-directory fresh-report-directory [private-earned-v1-save-directory]" >&2
  exit 2
fi
root="$(cd "$(dirname "$0")/.." && pwd)"
dotnet="$1"; export LD_LIBRARY_PATH="$2${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"; report="$3"
[[ ! -e "$report" ]] || { echo 'fresh report directory required' >&2; exit 2; }
mkdir -p "$report"
if [[ $# -eq 4 ]]; then export JIANXIA_PRIVATE_GROWTH_SAVES="$4"; fi
for suite in OrdinaryProgression OrdinaryGrowth; do
  "$dotnet" build "$root/tests/$suite/$suite.Tests.csproj" --nologo -m:1 --no-restore >"$report/$suite-build.log" 2>&1
  "$dotnet" "$root/tests/$suite/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$report/$suite.json" >"$report/$suite-run.log" 2>&1
  cat "$report/$suite-run.log"
done
