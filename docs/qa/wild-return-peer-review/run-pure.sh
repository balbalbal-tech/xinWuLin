#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source recovery-2350/tools/environment.sh
r="$PWD/recovery-2350/client/wild-return-peer-review"
python recovery-2350/run_bounded.py --timeout 45 --total-mib 1024 --process-mib 768 --log "$r/build1.log" -- dotnet build "$r/tests/Return.csproj" -m:1 -nodeReuse:false -p:UseSharedCompilation=false --nologo
python recovery-2350/run_bounded.py --timeout 15 --total-mib 512 --process-mib 384 --log "$r/test1.log" -- dotnet "$r/tests/bin/Debug/net8.0/Return.dll"
