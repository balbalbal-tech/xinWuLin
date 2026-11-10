#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/tmp" XDG_DATA_HOME="/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/user-data" XDG_CONFIG_HOME="/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/user-config" XDG_CACHE_HOME="/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/user-cache"
mkdir -p "$TMPDIR"
python - <<'VERIFY'
from pathlib import Path
import json,hashlib
p=Path("/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110")
for f,h in json.loads((p/'prepared-inputs.json').read_text()).items(): assert hashlib.sha256(Path(f).read_bytes()).hexdigest()==h,f
font=p/'assets/fonts/simhei.ttf';font.parent.mkdir(parents=True,exist_ok=True)
if not font.exists(): font.write_bytes(Path("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/fonts/simhei.ttf").read_bytes())
assert hashlib.sha256(font.read_bytes()).hexdigest()=="aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"
print('TRAINING_RETURN_PINS_AND_FONT_OK')
VERIFY
python "/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/verify_extract.py"
python "/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/check_main.py"
dotnet build "/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110/TrainingReturn.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "/workspace/scratch/82170c2f696a/training-inventory-return-validation-20261110"
