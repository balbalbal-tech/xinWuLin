#!/usr/bin/env bash
set -euo pipefail
here=$(cd -- "$(dirname -- "$0")/.." && pwd)
action=${1:-};kind=${2:-}
case "$kind" in MixedCold) project=Current44MixedCold;;FourRootMixed) project=Current44FourRootMixed;;TypedForeignCold) project=Current44TypedForeignCold;;*) echo 'Exact project MixedCold, FourRootMixed or TypedForeignCold required.' >&2;exit 2;;esac
case "$action" in build) test "$#" -eq 2;;run) test "$#" -eq 3;test ! -e "$3";;*) echo 'Only build PROJECT or run PROJECT FRESH_OUTPUT.' >&2;exit 2;;esac
: "${ROOT:?}" "${HOST_SNAPSHOT:?}" "${MAPS:?}" "${NATIVE_LUA:?}" "${DOTNET:?}" "${ARTIFACTS:?}" "${EVIDENCE:?}"
if [ "$kind" = MixedCold ];then : "${READONLY43_SAVE:?}" "${READONLY42_SAVE:?}";elif [ "$kind" = TypedForeignCold ];then : "${READONLY184_SAVE:?}";else : "${NETWORKING:?}";fi
if [ "$action" = run ];then python3 "$here/tools/check_paths.py" "$kind" "$3";else python3 "$here/tools/check_paths.py" "$kind";fi
test ! -e "$EVIDENCE";mkdir -p "$EVIDENCE"
finish() {
 original=$?;trap - EXIT;set +e
 python3 "$here/tools/verify_inputs.py" "$kind" > "$EVIDENCE/post-input-check.log" 2>&1
 post=$?;printf '%s\n' "$original" > "$EVIDENCE/operation.exit";printf '%s\n' "$post" > "$EVIDENCE/postcheck.exit"
 cat "$EVIDENCE/post-input-check.log"
 if [ "$original" -ne 0 ];then exit "$original";fi;exit "$post"
}
trap finish EXIT
python3 "$here/tools/verify_inputs.py" "$kind" | tee "$EVIDENCE/pre-input-check.log"
test "$("$DOTNET" --version)" = 8.0.415
export LD_LIBRARY_PATH="$(dirname -- "$NATIVE_LUA")${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
art="$ARTIFACTS/$kind"
if [ "$action" = build ];then
 test ! -e "$art";mkdir -p "$art"
 extra=();if [ "$kind" = FourRootMixed ];then extra+=("-p:NetworkingSnapshot=$NETWORKING");fi
 "$DOTNET" build "$here/$kind/$project.csproj" -m:1 --disable-build-servers --nologo -p:UseSharedCompilation=false "-p:HostSnapshot=$HOST_SNAPSHOT" "-p:BaseIntermediateOutputPath=$art/obj/" "-p:OutputPath=$art/bin/" "${extra[@]}"
 python3 "$here/tools/bind_artifacts.py" create "$kind" "$art/bin" "$art/BINDING.json"
else
 python3 "$here/tools/bind_artifacts.py" verify "$kind" "$art/bin" "$art/BINDING.json"
 if [ "$kind" = MixedCold ];then
  "$DOTNET" "$art/bin/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$READONLY43_SAVE" "$READONLY42_SAVE" "$3"
 elif [ "$kind" = TypedForeignCold ];then
  "$DOTNET" "$art/bin/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$READONLY184_SAVE" "$3"
 else
  "$DOTNET" "$art/bin/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$3"
 fi
fi
