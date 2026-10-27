from pathlib import Path
import json,hashlib,xml.etree.ElementTree as ET,difflib
W=Path.cwd(); D=W/'combat1202-production-layout-check-20261026'; L=D/'layout'; rows=[]; pins=[]
for name,kind in [('quest1201-main-integration-20261026/staged-manifest.json','quest'),('new-world-combat-restore-20261026/manifest.json','core'),('new-world-combat-quest-aggregate-20261026/manifest.json','store'),('new-world-combat-health-replication-20261026/manifest.json','health')]:
 p=W/name; raw=p.read_bytes(); m=json.loads(raw); pins.append({'manifest':name,'sha256':hashlib.sha256(raw).hexdigest(),'fileCount':len(m['files'])})
 for f in m['files']:
  t=f.get('targetPath',f['path'])
  if kind=='quest' and not t.startswith('server-business/Quest1201/'): continue
  s=Path(f['sourcePath']); s=s if s.is_absolute() else W/s; b=s.read_bytes(); assert hashlib.sha256(b).hexdigest()==f['sha256']; assert len(b)==f['bytes']; dst=L/t; dst.parent.mkdir(parents=True,exist_ok=True); dst.write_bytes(b); rows.append({'target':t,'sha256':f['sha256'],'bytes':len(b),'source':str(s)})
base=W/'quest1201-main-integration-20261026/overlay/server-business/Online/Jianxia2.BusinessHost.csproj'; b=base.read_text(); additions=['../WorldCombatQuestAggregate/store/CombatQuestAggregate.csproj','../CombatHealthReplication/CombatHealthReplication.csproj']; old=[x.attrib['Include'] for x in ET.fromstring(b).iter('ProjectReference')]; assert len(old)==23
new=b.replace('</Project>','  <ItemGroup>'+''.join('<ProjectReference Include="'+x+'" />' for x in additions)+'</ItemGroup>\n</Project>'); newrefs=[x.attrib['Include'] for x in ET.fromstring(new).iter('ProjectReference')]; assert newrefs==old+additions
out=D/'overlay/server-business/Online/Jianxia2.BusinessHost.csproj'; out.parent.mkdir(parents=True,exist_ok=True); out.write_text(new)
(D/'host-project.patch').write_text(''.join(difflib.unified_diff(b.splitlines(True),new.splitlines(True),fromfile='a/server-business/Online/Jianxia2.BusinessHost.csproj',tofile='b/server-business/Online/Jianxia2.BusinessHost.csproj')))
(D/'stage.json').write_text(json.dumps({'manifests':pins,'files':rows,'host':{'baseSha256':hashlib.sha256(base.read_bytes()).hexdigest(),'afterSha256':hashlib.sha256(out.read_bytes()).hexdigest(),'oldReferences':old,'addedReferences':additions,'oldCount':23,'newCount':25,'allOtherBytesPreserved':True,'compiled':False}},indent=2))
(D/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
print(json.dumps({'files':len(rows),'manifests':pins},indent=2))
