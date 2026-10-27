from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';R=W/'new-world-source-motion-host-20261026';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(R/'manifest.json')=='2e2b223ba6e9a7bcee6a72ffc3cdd4406ea3712e02b7ab4c72e71c9aae9d9656'
assert sha(R/'build/client/.godot/mono/temp/bin/Release/Jianxia2.Client.dll')=='7a1979dba89f238bceefb0e9d9be956df58b5ff34b30900d74f344d86aa551f5'
rows=json.load(open(R/'source-inputs.json'))['client']
for r in rows:assert sha(Path(r['compilePath']))==r['sha256']
proof=dict(status='PASS',previousCandidateDirectory=str(R.relative_to(W)),previousManifestSha256=sha(R/'manifest.json'),previousClientSha256=sha(R/'build/client/.godot/mono/temp/bin/Release/Jianxia2.Client.dll'),previousPhysicalSourceInputsUnchanged=len(rows),actualFailureRun='new-world-source-motion-runtime-qa-20261026/runs/20261026T213557Z',evidence='source GLTF99 channels were incorrectly equated with imported Godot Animation tracks; actual import hurt22/death25',importDiagnosticPath='new-world-source-motion-runtime-qa-20261026/diagnostic-import/result.json',importDiagnosticSha256=sha(W/'new-world-source-motion-runtime-qa-20261026/diagnostic-import/result.json'))
(T/'results/r1-history-integrity.json').write_text(json.dumps(proof,indent=2)+'\n');print('PASS original candidate history',len(rows),'source inputs retained')
