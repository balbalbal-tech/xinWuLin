#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source recovery-2350/tools/environment.sh
r="$PWD/recovery-2350/client/guide1206-destination"
python recovery-2350/run_bounded.py --timeout 90 --total-mib 2048 --process-mib 1536 --log "$r/build.log" -- dotnet build "$r/tests/Goal.csproj" -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:SourceRoot="$r/overlay" -p:SharedAssembly="$PWD/recovery-2350/server/ordinary-guide1206-paired/stage/client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll" --nologo
python recovery-2350/run_bounded.py --timeout 30 --total-mib 1024 --process-mib 768 --log "$r/test.log" -- dotnet "$r/tests/bin/Debug/net8.0/Goal.dll" "$PWD/recovery-2350/server/ordinary-guide1206-paired/stage/config/new-configured-world" "$PWD/recovery-2350/assets-restore/client/assets/maps/10001_wulingmeng/navigation.json.gz"
