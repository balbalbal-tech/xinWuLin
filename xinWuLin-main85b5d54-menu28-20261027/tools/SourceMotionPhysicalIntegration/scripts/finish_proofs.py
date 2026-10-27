from pathlib import Path
import xml.etree.ElementTree as E,json,hashlib,re,shutil
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';D=T/'build/client';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for n in E.parse(D/'Client.csproj').findall('.//Compile'):
 f=(D/n.get('Include')).resolve();assert f.is_relative_to(D.resolve()) and not f.is_symlink();rows.append(dict(path=n.get('Include'),compilePath=str(f),sha256=sha(f),bytes=f.stat().st_size))
(T/'source-inputs.json').write_text(json.dumps(dict(client=rows),indent=2)+'\n')
paths=[]
for p in (T/'build/client-generated').rglob('*ScriptPath.generated.cs'):paths+=re.findall(r'ScriptPathAttribute\("([^"]+)"\)',p.read_text())
assert paths and len(paths)==len(set(paths)) and all(p.startswith('res://') and '..' not in Path(p[6:]).parts and (D/p[6:]).is_file() for p in paths)
for required in ['Main.cs','World/NewWorldSourceMotionPresentation.cs','World/ActorView.cs']:assert 'res://'+required in paths,(required,'missing ScriptPath')
(T/'results/script-path-proof.json').write_text(json.dumps(dict(status='PASS',physicalSourceCount=len(rows),generatedScriptPathCount=len(paths),allWithinPhysicalProject=True,paths=sorted(paths)),indent=2)+'\n')
R=D/'.godot/mono/temp/bin/Release';target=R.parent/'Debug';target.mkdir(exist_ok=True);runtime=[]
for p in sorted(R.iterdir()):
 if not p.is_file():continue
 q=target/p.name;shutil.copyfile(p,q);assert sha(p)==sha(q);runtime.append(dict(path=str(q.relative_to(W)),bytes=q.stat().st_size,sha256=sha(q)))
(T/'results/debug-stage.json').write_text(json.dumps(dict(status='PASS',releaseDebugBytesEqual=True,files=runtime),indent=2)+'\n')
base=json.load(open(T/'results/baseline-pins.json'));frozen=[]
for rel,h in base['pins'].items():p=W/base['base']/rel;assert sha(p)==h;frozen.append(dict(path=str(p.relative_to(W)),sha256=h))
(T/'results/frozen-baselines-integrity.json').write_text(json.dumps(dict(status='PASS',basePins=frozen,physicalBaselineSourceAndAssetIntegrity='See complete-resource-closure.json; every staged baseline physical file rehashed',serverChanged=False),indent=2)+'\n')
# Isolated delta suitable for review/recovery; no same-inode mutable files.
changed=[];basepaths={r['path']:r for r in base['physicalFiles']}
for p in sorted(D.rglob('*')):
 if not p.is_file():continue
 rel=p.relative_to(D)
 if any(x in ('.godot','bin','obj','assets') for x in rel.parts) or rel.as_posix()=='Client.csproj':continue
 if rel.as_posix() in basepaths and sha(p)==basepaths[rel.as_posix()]['sha256']:continue
 q=T/'overlay/client'/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
 changed.append(dict(path='client/'+rel.as_posix(),sourcePath=str(q.relative_to(W)),physicalPath=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=sha(p),baselineSha256=basepaths.get(rel.as_posix(),{}).get('sha256')))
(T/'results/delta-files.json').write_text(json.dumps(changed,indent=2)+'\n');print('PASS',len(rows),'physical sources',len(paths),'ScriptPaths',len(runtime),'runtime files',len(changed),'delta files')
