#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-source-description-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python - <<'VERIFY'
import json,hashlib,pathlib
for f,h in json.loads(pathlib.Path("/workspace/scratch/82170c2f696a/inventory-source-description-validation-20261110/prepared-inputs.json").read_text()).items(): assert hashlib.sha256(pathlib.Path(f).read_bytes()).hexdigest()==h,f
print("DESCRIPTION_INPUT_PINS_OK")
VERIFY
dotnet build "/workspace/scratch/82170c2f696a/inventory-source-description-validation-20261110/Description.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "/workspace/scratch/82170c2f696a/inventory-source-description-validation-20261110/bin/Debug/net8.0/Description.dll" "/workspace/scratch/82170c2f696a/inventory-source-description-validation-20261110/source-records.json"
