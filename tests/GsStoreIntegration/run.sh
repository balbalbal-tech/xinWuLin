#!/usr/bin/env bash
set -euo pipefail
repo=$(cd "$(dirname "$0")/../.." && pwd)
cd "$repo"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
data=/workspace/scratch/82170c2f696a/npc-journal-selection-20261108
out=${1:?new output directory required}
test ! -e "$out"
mkdir "$out"
exec 9>/workspace/scratch/82170c2f696a/recovery-2350/runtime.lock
flock -n 9
bounded(){ local name=$1;shift; python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log "$out/$name.log" -- "$@"; }
bounded cas-build dotnet build tests/CombinedGuideContactRootCas -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory="$host" --nologo
bounded cas-run dotnet tests/CombinedGuideContactRootCas/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$data" "$out/cas-fixture"
bounded cancel-build dotnet build tests/CombinedGuideCancel -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory="$host" --nologo
bounded cancel-run dotnet tests/CombinedGuideCancel/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$data" "$out/cancel-fixture"
bounded compatibility dotnet run --project tests/GsFreshProfileStore/Compatibility.csproj -p:HostAssemblyDirectory="$host" -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$data" "$out/compatibility-fixture"
bounded gs-tcp dotnet run --project tests/GsSelectedReadTcp/Test.csproj -p:HostAssemblyDirectory="$host" -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$repo" "$out/gs-fixture" "$data/client/assets/maps"
