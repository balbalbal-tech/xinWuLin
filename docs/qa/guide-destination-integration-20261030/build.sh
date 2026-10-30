#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source recovery-2350/tools/environment.sh
r="$PWD/recovery-2350/integration-guide-destination"
python recovery-2350/run_bounded.py --timeout 360 --total-mib 6144 --process-mib 4096 --log "$r/client-build2.log" -- dotnet build "$r/stage/client/Jianxia2.Client.csproj" -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:RestoreSources="$GODOT_NUGET_SOURCE" --nologo
