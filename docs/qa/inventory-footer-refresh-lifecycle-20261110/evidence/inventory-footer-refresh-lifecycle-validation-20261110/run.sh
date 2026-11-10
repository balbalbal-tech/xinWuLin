#!/bin/bash
set -euo pipefail
finish() {
 original=$?;trap - EXIT
 post=0
 python /workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/verify_assets_after.py "$original" || post=$?
 if [ "$post" -ne 0 ]; then exit "$post"; fi
 exit "$original"
}
trap finish EXIT
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/tmp XDG_DATA_HOME=/workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/user-data XDG_CONFIG_HOME=/workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/user-config XDG_CACHE_HOME=/workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/user-cache
mkdir -p "$TMPDIR"
python /workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/verify_sources.py
python /workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/prepare_assets.py
dotnet build /workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110/InventoryFooterRefresh.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path /workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110
