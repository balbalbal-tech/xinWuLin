from pathlib import Path
import xml.etree.ElementTree as E,json,hashlib,re,shutil
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';out={}
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for k,proj in [('shared','Jianxia2.Shared.csproj'),('server','Jianxia2.BusinessHost.csproj'),('client','Client.csproj')]:
 p=T/'build'/k/proj;rows=[]
 for n in E.parse(p).findall('.//Compile'):
  if 'Include' not in n.attrib:continue
  f=(p.parent/n.attrib['Include']).resolve();rows.append(dict(source=str(f),compilePath=str(f),link=n.get('Link',n.get('Include')),sha256=sha(f)))
 out[k]=rows
(T/'source-inputs.json').write_text(json.dumps(out,indent=2)+'\n')
P=T/'build/client';paths=[]
for p in (T/'build/client-generated').rglob('*ScriptPath.generated.cs'):paths+=re.findall(r'ScriptPathAttribute\("([^"]+)"\)',p.read_text())
assert all(s.startswith('res://') and '..' not in Path(s[6:]).parts and (P/s[6:]).is_file() for s in paths)
assert len(paths)==len(set(paths))
assert all(sha(Path(r['compilePath']))==r['sha256'] for r in out['client'])
proof=dict(passed=True,physicalSources=len(out['client']),sourceCopiesMatch=True,generatedScriptPathCount=len(paths),allWithinProject=True,paths=sorted(paths))
(T/'results/script-path-proof.json').write_text(json.dumps(proof,indent=2)+'\n')
R=P/'.godot/mono/temp/bin/Release';D=R.parent/'Debug';D.mkdir(exist_ok=True);rows=[]
for f in sorted(R.iterdir()):
 if f.is_file():
  p=D/f.name
  if p.exists():p.unlink()
  shutil.copyfile(f,p);assert f.read_bytes()==p.read_bytes();rows.append(dict(path=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=sha(p)))
(T/'results/debug-stage.json').write_text(json.dumps(dict(status='PASS',releaseDebugBytesEqual=True,files=rows),indent=2)+'\n')
print('script paths',len(paths),'copied runtime files',len(rows))
