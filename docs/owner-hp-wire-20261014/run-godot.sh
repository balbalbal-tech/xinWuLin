#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
source env.sh
RUN="$PWD/${1:?fresh run directory}"
[[ ! -e "$RUN" ]]; mkdir -p "$RUN"
"$D" source/tests/MobileAttributeAdmission/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$RUN/host" --serve > "$RUN/host.log" 2>&1 &
host=$!
cleanup() { touch "$RUN/host/stop"; wait "$host" || true; }
trap cleanup EXIT
for i in $(seq 1 300); do [[ -f "$RUN/host/ready.json" ]] && break; kill -0 "$host"; sleep .1; done
[[ -f "$RUN/host/ready.json" ]]
source /tmp/jianxia-godot-toolchain-20261014/env.sh
export LD_LIBRARY_PATH="/tmp/jianxia-runtime-dependencies-20261014/native-build${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
timeout 300 "$GODOT4" --headless --path "$PWD/source/client" res://QA/OwnerHpWireAcceptance.tscn -- --mobile-owner-hp-fixture-v1 --owner-hp-host-control "$RUN/host" --owner-hp-output "$RUN/client" > "$RUN/godot.log" 2>&1
cat "$RUN/client/report.json"
