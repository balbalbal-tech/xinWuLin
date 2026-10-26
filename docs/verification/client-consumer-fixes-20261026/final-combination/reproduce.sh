#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source cumulative-compile-20261025/env.sh
p="$PWD/client-consumer-fixes-20261026/final-combination"
dest="${1:?Supply a fresh evidence directory under the workspace or /tmp}"
if [ -e "$dest" ]; then echo "Refusing to overwrite existing evidence: $dest" >&2; exit 2; fi
mkdir -p "$dest"
dest="$(realpath "$dest")"
python3 - "$p" <<'PY'
from pathlib import Path
import json,hashlib,sys
p=Path(sys.argv[1]); root=p.parent.parent
sha=lambda f:hashlib.sha256(Path(f).read_bytes()).hexdigest()
assert (root/'npc-configured-click-reach-20261026/client-build/Client.csproj').read_bytes()==(p/'Client.final.csproj.txt').read_bytes()
for name in ['source-inputs.before.json','client-source-inputs.json','frozen-packet-manifests.json']:
 for r in json.loads((p/name).read_text()): assert sha(r['path'])==r['sha256'],r['path']
state=json.loads((p/'references-resources.before.json').read_text())
for r in state['references']:assert sha(r['path'])==r['sha256']
for r in state['embeddedResources']:assert sha(r['include'])==r['sha256']
print('PASS pinned source/reference/resource preflight')
PY
bash "$p/build-client.sh" 2>&1 | tee "$dest/client-build.log"
bash "$p/build-pdb-audit.sh" 2>&1 | tee "$dest/pdb-audit-build.log"
client="$PWD/npc-configured-click-reach-20261026/client-build/.godot/mono/temp/bin/Release"
dotnet "$p/pdb-audit/bin/Release/net8.0/PdbAudit.dll" "$client/Jianxia2.Client.pdb" "$client/Jianxia2.Client.dll" "$p/client-source-inputs.json" "$dest" 2>&1 | tee "$dest/pdb-audit.log"
sha256sum "$client/Jianxia2.Client.dll" "$client/Jianxia2.Client.pdb" > "$dest/client-artifact-hashes.txt"
