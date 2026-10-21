#!/usr/bin/env bash
# Repository-relative test-only entry. Does not build or modify production projects.
set -euo pipefail
: "${CHANYUAN_TEST_WINDOW_GRANTED:?explicit scheduler grant required}"
suite=$(cd "$(dirname "$0")" && pwd)
root=${CHANYUAN_SOURCE_ROOT:-$(cd "$suite/../.." && pwd)}
host=${CHANYUAN_HOST_SNAPSHOT:-$root/server-business/Online/bin/Debug/net8.0}
network=${CHANYUAN_CLIENT_NETWORKING:-$root/client/Networking}
client=${CHANYUAN_CLIENT_BIN:-$root/client/.godot/mono/temp/bin/Debug}
export DOTNET_PROCESSOR_COUNT=${DOTNET_PROCESSOR_COUNT:-2}
check_project(){ case "$1" in Protocol|OrdinaryTCP|HostCold|Receiver|SourceBinding|InteropTCP) ;; *) echo 'unknown test project' >&2; exit 2;; esac; }
build_one(){
  check_project "$1"
  dotnet build "$suite/$1/$1.csproj" -p:ChanyuanSourceRoot="$root" -p:HostSnapshot="$host" -p:ClientSnapshot="$network" -p:ClientBin="$client" -p:UseSharedCompilation=false -m:1 --ignore-failed-sources -v:minimal
}
fresh(){ [[ ! -e "$1" ]] || { echo 'fresh output required' >&2; exit 2; }; }
phase=${1:?build-all|build|protocol|receiver|metadata|cold|tcp|interop};shift
case "$phase" in
 build-all) for p in Protocol OrdinaryTCP HostCold Receiver SourceBinding InteropTCP;do build_one "$p";done ;;
 build) build_one "${1:?project required}" ;;
 protocol) dotnet "$suite/Protocol/bin/Debug/net8.0/Protocol.dll" ;;
 receiver) dotnet "$suite/Receiver/bin/Debug/net8.0/Receiver.dll" ;;
 metadata) dotnet "$suite/SourceBinding/bin/Debug/net8.0/SourceBinding.dll" "$root/client" "$client" "$host" ;;
 cold)
  : "${CHANYUAN_MAPS:?exact original maps archive required}"
  oldextended=${1:?exited35 extended save};olddead=${2:?exited35 death save};out=${3:?fresh output};fresh "$out"
  dotnet "$suite/HostCold/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$CHANYUAN_MAPS" "$oldextended" "$olddead" "$out" ;;
 tcp)
  : "${CHANYUAN_MAPS:?exact original maps archive required}"
  world=${1:?standard|field|endurance};scenario=${2:?basic|handshake-only|extended|counter-death};out=${3:?fresh output};fresh "$out"
  dotnet "$suite/OrdinaryTCP/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$CHANYUAN_MAPS" "$out" "$world" "$scenario" ;;
 interop)
  : "${CHANYUAN_MAPS:?exact original maps archive required}"
  out=${1:?fresh output};fresh "$out"
  dotnet "$suite/InteropTCP/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$CHANYUAN_MAPS" "$out" endurance interop ;;
 *) echo 'unknown phase' >&2;exit 2 ;;
esac
