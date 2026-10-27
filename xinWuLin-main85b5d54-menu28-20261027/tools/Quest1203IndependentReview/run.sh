#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
fixtures="${1:-$(mktemp -d /tmp/quest1203-independent-fixtures-XXXXXX)}"
mkdir -p "$fixtures"
for name in Model Disk Authority Rehash Ui; do
 dotnet build "${name}Review.csproj" --configfile NuGet.Config --nologo -m:1 --disable-build-servers -p:UseSharedCompilation=false > "${name,,}-build.log"
done
dotnet bin/Debug/net8.0/ModelReview.dll > model-tests.json
dotnet bin/Debug/net8.0/UiReview.dll > ui-tests.json
dotnet bin/Debug/net8.0/DiskReview.dll config/quest1201-policy.json config/monster-registry.json "$fixtures/disk" > disk-tests.json
dotnet bin/Debug/net8.0/AuthorityReview.dll config/quest1201-policy.json config/monster-registry.json "$fixtures/authority" > authority-tests.json
full=$(find "$fixtures/disk" -maxdepth 1 -type d -name 'full-*' | head -1)
dotnet bin/Debug/net8.0/RehashReview.dll config/quest1201-policy.json config/monster-registry.json "$full" "$fixtures/rehash" > rehash-tests.json
python3 - <<'PY2'
import json
for n in ['model','disk','authority','rehash','ui']:
 r=json.load(open(n+'-tests.json'));print(n,r['status'],r['passed'],r['failed']);assert r['failed']==0
PY2
