from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';paths=[T/'README.md',T/'manifest.json',T/'source-inputs.json']
paths+=sorted((T/'build').glob('*.py'))
paths += [T/'build/tests/Program.cs',T/'build/tests/Tests.csproj']
for name in ['shared-pdb-proof.json','server-pdb-proof.json','client-pdb-proof.json','script-path-proof.json','debug-stage.json','resource-stage-proof.json','frozen-baselines-integrity.json','pure-tests.json','actual-genesis-health.json','actual-genesis-roster.json','actual-guide-reply-fixtures.json','compat1202-tests.json','latest-compat1202-tcp-run.json','latest-tcp-run.json','readonly-build-summary.json']:
 paths.append(T/'results'/name)
run=Path(json.load(open(T/'results/latest-tcp-run.json'))['directory'])
paths += [run/'restart-receipt.json',run/'fresh/result.json',run/'fresh/actual-prerequisite1201-1202/result.json',run/'reopened/result.json']
compat=Path(json.load(open(T/'results/latest-compat1202-tcp-run.json'))['directory'])
paths += [compat/'restart-receipt.json',compat/'fresh/result.json',compat/'reopened/result.json',T/'build/compat1202-tests/Program.cs',T/'build/compat1202-tests/Tests.csproj']
for stem in ['raw_movement_read_cancel_probe','raw_foreground_capability_probe']:
 latest=T/'results'/('latest-'+stem+'.json');paths.append(latest);probe=Path(json.load(open(latest))['directory']);paths += [probe/'process-receipt.json',probe/'evidence/result.json']
 if (probe/'reopened/result.json').is_file():paths.append(probe/'reopened/result.json')
rows=[]
for p in paths:
 assert p.is_file();rows.append(dict(sourcePath=str(p.relative_to(W)),path='tools/NewWorldGuide1203Host/'+str(p.relative_to(T)),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
manifest=dict(kind='NEW explicitGuide1203 Host tested evidence publication',files=rows,fileCount=len(rows),totalBytes=sum(r['bytes'] for r in rows),noAccessTokensIncluded=True,engineAccepted=False)
(T/'publication-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print('evidence files',len(rows),'bytes',manifest['totalBytes'])
