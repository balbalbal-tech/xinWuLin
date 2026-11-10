#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
s=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/ordinary-dialogue-player-name-20261110
export TMPDIR="$s/tmp" XDG_DATA_HOME="$s/user-data" XDG_CONFIG_HOME="$s/user-config" XDG_CACHE_HOME="$s/user-cache"
export DIALOGUE_MANIFEST="$s/manifest.json" JX2_NORMAL_QA_CONFIG="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world"
mkdir -p "$TMPDIR"
[[ ! -e "$s/started-$2" ]]; touch "$s/started-$2"
python - "$s" <<'VERIFY'
import pathlib,json,hashlib,sys
s=pathlib.Path(sys.argv[1]);m=json.loads((s/'manifest.json').read_text())
for group in ['sources','references','reference_symbols','configuration','helpers','inputs','static_owner']:
 for p,h in m[group].items():assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
for k,v in m['resources'].items():
 p=s/k[6:];assert hashlib.sha256(pathlib.Path(v['original']).read_bytes()).hexdigest()==v['sha256'],v['original']
 assert hashlib.sha256(p.read_bytes()).hexdigest()==v['sha256'] and p.is_symlink()==(v['fixture_kind']=='symlink'),k
print('ALL_INPUT_PINS_OK; two fault-injection JSON files are independent regular copies; main resource hashes checked')
VERIFY
dotnet build "$s/DialoguePlayerNameHarness.csproj" -m:1 -p:DirectoryBuildPropsPath="$s/OutPaths.props" -p:UseSharedCompilation=false -p:BuildInParallel=false -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "$s"
