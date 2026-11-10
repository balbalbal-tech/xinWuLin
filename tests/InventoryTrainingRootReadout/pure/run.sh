#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-training-root-readout-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python - <<'VERIFY'
from pathlib import Path
import json,hashlib
p=Path("/workspace/scratch/82170c2f696a/inventory-training-root-readout-validation-20261110")
for f,h in json.loads((p/'prepared-inputs.json').read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
print('READOUT_CURRENT_PRODUCER_AND_INPUT_PINS_OK')
VERIFY
dotnet build "/workspace/scratch/82170c2f696a/inventory-training-root-readout-validation-20261110/Readout.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "/workspace/scratch/82170c2f696a/inventory-training-root-readout-validation-20261110/bin/Debug/net8.0/Readout.dll" "/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0" "/workspace/scratch/82170c2f696a/inventory-training-root-readout-validation-20261110/store-input-manifest.json"
