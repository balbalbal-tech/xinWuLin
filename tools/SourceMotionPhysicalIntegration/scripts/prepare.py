from pathlib import Path
import shutil,os,json,hashlib,xml.etree.ElementTree as E
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';B=W/'new-world-quest1203-host-20261026';D=T/'build/client';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pins={'manifest.json':'f1e0bf39df634e39991501f8e49d8240b32243af1bc6e7b0f22508ba98743e2a','build/client/.godot/mono/temp/bin/Release/Jianxia2.Client.dll':'45749a334eb66b5b53913fe1bff4ed79b2bb921a8c66ec1a62641800af87be7b','build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll':'8a31a1986f2370909e7366e2c680f9659ff1f476bf7c49411c5bdf1853925c0f'}
for rel,h in pins.items(): assert sha(B/rel)==h,(rel,'baseline pin mismatch')
rows=[]
for p in sorted((B/'build/client').rglob('*')):
 rel=p.relative_to(B/'build/client')
 if any(x in ('.godot','obj','bin') for x in rel.parts):continue
 if p.is_symlink():raise RuntimeError('symlink '+str(p))
 if not p.is_file():continue
 q=D/rel;q.parent.mkdir(parents=True,exist_ok=True)
 if q.exists():raise RuntimeError('prepare only on fresh target '+str(q))
 if rel.parts[0]=='assets':os.link(p,q) # immutable assets only; never written by this lane
 else:shutil.copyfile(p,q);assert p.stat().st_ino!=q.stat().st_ino
 rows.append(dict(path=rel.as_posix(),sourcePath=str(p.relative_to(W)),bytes=p.stat().st_size,sha256=sha(p),immutableAssetHardlink=rel.parts[0]=='assets'))
for p in (W/'new-world-combat-source-motion-20261026/overlay/client').rglob('*'):
 if p.is_file():q=D/p.relative_to(W/'new-world-combat-source-motion-20261026/overlay/client');q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
# Retained external code-folder resource: absence from prior staging was not absence from original source.
p=W/'endurance-camp-host/checkout/client/SkillVisual/Unarmed/Source/unarmed-m1.json';q=D/'SkillVisual/Unarmed/Source/unarmed-m1.json';q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q);assert sha(q)=='e571a696d2af0c81300a7b6a783cf36a8062ff69c53e9bfa08666a8f230a2d30'
shutil.copyfile(B/'build/NuGet.Config',T/'build/NuGet.Config')
(T/'results/baseline-pins.json').write_text(json.dumps(dict(base=str(B.relative_to(W)),pins=pins,physicalFiles=rows),indent=2)+'\n')
print('physical files staged',len(rows),'with immutable assets only hardlinked')
