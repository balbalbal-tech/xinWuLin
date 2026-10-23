"""Exercise the actual C# authoring CLI against an explicitly supplied, pinned real-source spec."""
import argparse, copy, hashlib, json, os, subprocess
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dll',type=Path,required=True);p.add_argument('--input',type=Path,required=True);p.add_argument('--workdir',type=Path,required=True);a=p.parse_args()
for value in (a.dll,a.input,a.workdir):
 if not value.is_absolute():raise ValueError('absolute paths required')
a.workdir.mkdir() # Refuse any existing work directory; never modify the source input.
spec=json.loads(a.input.read_bytes());checks=[]
def invoke(path,out):
 return subprocess.run(['dotnet',str(a.dll),'--input',str(path),'--output',str(out)],text=True,capture_output=True)
valid=a.workdir/'valid';result=invoke(a.input,valid)
if result.returncode:raise RuntimeError(result.stderr)
receipt=json.loads((valid/'join-policy-preparation-receipt.json').read_bytes())
if receipt['productionEnabled'] or receipt['nativeRootsAllocated'] or receipt['listenerOpened']:raise AssertionError('side effects')
checks.append('real source candidate generation')
def bad(label,change,expected):
 value=copy.deepcopy(spec);change(value);path=a.workdir/(label+'.json');path.write_text(json.dumps(value,ensure_ascii=False));out=a.workdir/(label+'-out');r=invoke(path,out)
 if r.returncode==0 or expected not in r.stderr or out.exists():raise AssertionError((label,r.returncode,r.stderr))
 checks.append(label)
bad('unknown_index',lambda x:x['maps'][0]['excludedDat'].append({'index':2147483647,'reason':'negative test'}),'join_authoring_unknown_dat')
retained=next((m['mapId'],s) for m in receipt['maps'] for s in m['ini'] if not s['excluded'])
def legal(x):
 m=next(m for m in x['maps'] if m['sourceGsMapId']==retained[0]);m['excludedIni'].append({'index':retained[1]['index'],'reason':'negative resolved exclusion'})
bad('resolved_sort',legal,'source_join_exclusion_cannot_exclude_resolved_ini')
# A source fixture with multiple explicit omissions proves that undeclared remaining anomalies still fail.
def partial(x):
 m=next(m for m in x['maps'] if len(m['excludedIni'])+len(m['excludedDat'])>1)
 (m['excludedIni'] if m['excludedIni'] else m['excludedDat']).pop()
bad('undeclared_remainder',partial,'join_authoring_unresolved_remainder')
def duplicate(x):
 m=x['maps'][0];rows=m['excludedIni'] or m['excludedDat'];rows.append(copy.deepcopy(rows[0]))
bad('duplicate_selection',duplicate,'source_join_exclusion_duplicate_exclusion')
# Empty overlays reach the real reader; this deliberately stale loose-backed inventory must fail.
# This is an empty-array boundary check, not proof that a pak-only source fixture is closed.
bad('empty_overlay_boundary',lambda x:x['maps'][0].update(mapSourceOverlays=[]),'join_authoring_inventory_pin')
bad('inventory_pin',lambda x:x['maps'][0].update(sourceInventorySha256='0'*64),'join_authoring_inventory_pin')
def unused(x):
 x['maps'][0]['mapSourceOverlays'].append(copy.deepcopy(x['maps'][1]['mapSourceOverlays'][0]))
bad('unused_overlay',unused,'join_authoring_unused_overlay')
bad('unknown_field',lambda x:x.update(unrecognized=True),'could not be mapped')
def omitted(x):
 rows=x['maps'][0]['excludedIni'] or x['maps'][0]['excludedDat'];del rows[0]['index']
bad('missing_numeric_index',omitted,'required properties')
before={f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in valid.iterdir()};r=invoke(a.input,valid)
assert r.returncode!=0 and 'join_authoring_output_exists' in r.stderr
assert before=={f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in valid.iterdir()}
checks.append('existing_output_preserved')
print(json.dumps({'passed':True,'checks':len(checks),'cases':checks,'actualCSharpCli':True,'productionEnabled':False},indent=2))
