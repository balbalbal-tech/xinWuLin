#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109/tmp XDG_DATA_HOME=/workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109/user-data XDG_CONFIG_HOME=/workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109/user-config XDG_CACHE_HOME=/workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109/user-cache
mkdir -p "$TMPDIR"
python - <<'VERIFY'
import pathlib,json,hashlib
s=pathlib.Path('/workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109')
for p,h in json.loads((s/'prepared-inputs.json').read_text()).items():
    assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
print('DAMAGE_PRESENTATION_INPUT_SHA_OK')
VERIFY
dotnet build /workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109/DamagePresentation.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path /workspace/scratch/82170c2f696a/training-damage-presentation-validation-20261109
