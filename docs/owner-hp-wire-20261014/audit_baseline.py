from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent;index={}
for p in (R/'evidence').glob('*-tree.json'):
 name=p.name[:-10]
 prefix={'root':'','client-root':'client','tests-root':'tests'}.get(name,name.replace('client-','client/').replace('tests-','tests/'))
 t=json.loads(p.read_text());assert not t['truncated']
 for x in t['tree']:
  if x['type']=='blob':index[(prefix+'/' if prefix else '')+x['path']]=x
rows=[];missing=[];mismatch=[]
# Verify copied preimages rather than racing the author's new edits.
for base in ['native-ping-candidate/source','player-script-bridge-candidate/source']:
 source=R.parent/base
 for p in source.rglob('*'):
  if any(x in ('bin','obj','.godot') for x in p.relative_to(source).parts):continue
  if p.suffix not in ['.cs','.csproj','.c','.h','.godot','.tscn']:continue
  key=str(p.relative_to(source))
  if base.startswith('player-script') and (not key.startswith('server/GS/') or '/PlayerScriptBridge/' in key):continue
  b=p.read_bytes();h=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
  if key not in index:missing.append(key)
  elif h!=index[key]['sha']:mismatch.append(key)
  else:
   rows.append({'path':key,'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'gitBlobSha1':h})
   dest=R/'preimages'/key;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(b)
(R/'evidence/BASELINE_INDEX.json').write_text(json.dumps(index,indent=2)+'\n');(R/'evidence/BASELINE_MATCHED.json').write_text(json.dumps(rows,indent=2)+'\n');(R/'evidence/BASELINE_GAPS.json').write_text(json.dumps({'missing':missing,'mismatch':mismatch},indent=2)+'\n')
print('matched',len(rows),'missing',len(missing),'mismatch',len(mismatch));print(missing);print(mismatch)
