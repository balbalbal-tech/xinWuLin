#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/training-equipment-receipt-feedback-validation-20261109/tmp
mkdir -p "$TMPDIR"
python - <<'VERIFY'
import pathlib,json,hashlib
s=pathlib.Path('/workspace/scratch/82170c2f696a/training-equipment-receipt-feedback-validation-20261109')
for p,h in json.loads((s/'prepared-inputs.json').read_text()).items():
    assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
print('RECEIPT_FEEDBACK_INPUT_SHA_OK')
VERIFY
dotnet build /workspace/scratch/82170c2f696a/training-equipment-receipt-feedback-validation-20261109/Feedback.csproj --configfile /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/CombatTestItemGate/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet /workspace/scratch/82170c2f696a/training-equipment-receipt-feedback-validation-20261109/bin/Debug/net8.0/Feedback.dll
