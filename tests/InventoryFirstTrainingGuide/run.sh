#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-first-training-guide-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python - <<'VERIFY'
from pathlib import Path
import hashlib,json
p=Path("/workspace/scratch/82170c2f696a/inventory-first-training-guide-validation-20261110")
for f,h in json.loads((p/'prepared-inputs.json').read_text()).items():assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
print('RETIREMENT_INPUTS_OK')
VERIFY
python "/workspace/scratch/82170c2f696a/inventory-first-training-guide-validation-20261110/verify_extract.py"
dotnet build "/workspace/scratch/82170c2f696a/inventory-first-training-guide-validation-20261110/Guide.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "/workspace/scratch/82170c2f696a/inventory-first-training-guide-validation-20261110/bin/Debug/net8.0/Guide.dll" "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world/population.packed.v1.json" "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/configured-world/maps.NEW168-170.v1.json"
