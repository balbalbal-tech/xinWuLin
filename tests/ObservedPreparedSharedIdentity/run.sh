set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
TARGET="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
EXPECTED=/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/ObservedPreparedSharedIdentity
test "$TARGET" = "$EXPECTED"
test "$PWD" = /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108
export DOTNET_CLI_HOME="$TARGET/cache/dotnet-home"
export XDG_CACHE_HOME="$TARGET/cache/xdg"
export XDG_RUNTIME_DIR="$TARGET/cache/xdg-runtime"
export NUGET_PACKAGES="$TARGET/cache/nuget-packages"
export NUGET_HTTP_CACHE_PATH="$TARGET/cache/nuget-http"
export NUGET_SCRATCH="$TARGET/cache/nuget-scratch"
export TMPDIR="$TARGET/tmp" TMP="$TARGET/tmp" TEMP="$TARGET/tmp"
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_NOLOGO=1 MSBUILDDISABLENODEREUSE=1
mkdir -p "$TMPDIR" "$XDG_RUNTIME_DIR" "$DOTNET_CLI_HOME"
chmod 700 "$XDG_RUNTIME_DIR"
printf 'ACTUAL_GUARD_HEAP DOTNET_GCHeapHardLimit=%s COMPlus_GCHeapHardLimit=%s\n' "${DOTNET_GCHeapHardLimit-}" "${COMPlus_GCHeapHardLimit-}"
test "${DOTNET_GCHeapHardLimit-}" = 0x18000000
printf 'BOUND_TARGET=%s CWD=%s CACHE_ROOT=%s\n' "$TARGET" "$PWD" "$TARGET/cache"
python tests/ObservedPreparedSharedIdentity/verify_inputs.py
dotnet msbuild /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/shared/Jianxia2.Shared.csproj -nologo -p:Configuration=Release -getItem:Compile,EmbeddedResource,Content -getProperty:NETCoreSdkVersion,Configuration,AssemblyName,RootNamespace,TargetFramework,ImplicitUsings,Nullable,LangVersion,DefineConstants,CheckForOverflowUnderflow,Optimize,Deterministic,DebugType,TreatWarningsAsErrors > tests/ObservedPreparedSharedIdentity/official-sdk-items.json
dotnet msbuild /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/ObservedPreparedSharedIdentity/Build/Jianxia2.Shared.csproj -nologo -p:Configuration=Release -getItem:Compile,EmbeddedResource,Content -getProperty:NETCoreSdkVersion,Configuration,AssemblyName,RootNamespace,TargetFramework,ImplicitUsings,Nullable,LangVersion,DefineConstants,CheckForOverflowUnderflow,Optimize,Deterministic,DebugType,TreatWarningsAsErrors > tests/ObservedPreparedSharedIdentity/isolated-sdk-items.json
python tests/ObservedPreparedSharedIdentity/verify_sdk_items.py
dotnet build tests/ObservedPreparedSharedIdentity/Build/Jianxia2.Shared.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ObservedPreparedSharedIdentity/NuGet.Config -v:q
dotnet build tests/ObservedPreparedSharedIdentity/Verifier/Verifier.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ObservedPreparedSharedIdentity/NuGet.Config -v:q
dotnet tests/ObservedPreparedSharedIdentity/Verifier/bin/Release/net8.0/Verifier.dll
python tests/ObservedPreparedSharedIdentity/verify_inputs.py
