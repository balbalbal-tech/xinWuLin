#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110/tmp
mkdir -p "$TMPDIR"
python - <<'VERIFY'
import pathlib,json,hashlib
s=pathlib.Path('/workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110')
for p,h in json.loads((s/'prepared-inputs.json').read_text()).items():
    assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
print('RECEIVE_DEADLINE_INPUT_SHA_OK')
VERIFY
dotnet build /workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110/baseline/Baseline.csproj --configfile /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/CombatTestItemGate/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet /workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110/baseline/bin/Debug/net8.0/Baseline.dll
dotnet build /workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110/candidate/Deadline.csproj --configfile /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/CombatTestItemGate/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet /workspace/scratch/82170c2f696a/training-equipment-receive-deadline-validation-20261110/candidate/bin/Debug/net8.0/Deadline.dll
