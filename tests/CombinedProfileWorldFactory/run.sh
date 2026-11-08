#!/usr/bin/env bash
set -euo pipefail
if [ "$#" -ne 5 ]; then echo 'usage: run.sh owned-repo baseline fresh-root maps host-assemblies' >&2; exit 2; fi
owned=$(realpath "$1")
dotnet run --project "$owned/tests/CombinedProfileWorldFactory/Test.csproj" -p:UseSharedCompilation=false -p:BuildInParallel=false -p:HostAssemblyDirectory="$5" -- "$owned" "$2" "$3" "$4"
