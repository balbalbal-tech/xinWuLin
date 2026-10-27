from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-combat-host-20261026';paths=[T/'README.md',T/'manifest.json',T/'source-inputs.json']
paths+=sorted((T/'build').glob('*.py'))
paths += [T/'build/tests/Program.cs',T/'build/tests/Tests.csproj']
for name in ['shared-pdb-proof.json','server-pdb-proof.json','client-pdb-proof.json','script-path-proof.json','debug-stage.json','resource-stage-proof.json','frozen1201-integrity.json','pure-tests.json','actual-genesis-health.json','actual-genesis-roster.json','latest-tcp-run.json']:
 paths.append(T/'results'/name)
run=Path(json.load(open(T/'results/latest-tcp-run.json'))['directory'])
paths += [run/'restart-receipt.json',run/'fresh/result.json',run/'reopened/result.json']
rows=[]
for p in paths:
 assert p.is_file();rows.append(dict(sourcePath=str(p.relative_to(W)),path='tools/NewWorldCombatHost/'+str(p.relative_to(T)),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
manifest=dict(kind='NEW combat1202 Host tested evidence publication',files=rows,fileCount=len(rows),totalBytes=sum(r['bytes'] for r in rows),noAccessTokensIncluded=True,engineAccepted=False)
(T/'publication-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print('evidence files',len(rows),'bytes',manifest['totalBytes'])
