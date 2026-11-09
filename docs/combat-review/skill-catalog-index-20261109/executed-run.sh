set -eu
root=/workspace/scratch/82170c2f696a
stage=$root/independent-skill-catalog-performance-20261109
repo=$root/xinwulin-clean-clone-20261108
shared=$root/main-integration-validation-20261109/map-options-union/build/Jianxia2.Shared/bin/Debug/net8.0
source "$root/cloud-toolchain-20261108/env.sh"
export DOTNET_PROCESSOR_COUNT=2 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 TMPDIR="$stage/tmp" TMP="$stage/tmp" TEMP="$stage/tmp"
mkdir -p "$stage/tmp"
python3 "$stage/verify_inputs.py"
dotnet build "$stage/tests/Test.csproj" -c Release -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false --configfile "$repo/tests/ActorViewThinBaseline/NuGet.Config" -v:q
dotnet "$stage/tests/bin/Release/net8.0/Test.dll" "$stage" "$repo" "$shared"
