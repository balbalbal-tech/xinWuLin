from pathlib import Path
import hashlib,json,os,shutil
B=Path('recovery-2350');H=B/'integration-guide-destination';S=H/'stage';base=B/'server/ordinary-guide1206-paired/stage';hotfix=B/'server/guide-goal-host/stage';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert (H/'BASE_HEAD.txt').exists(),'parent published hotfix head required'
rows={};changes=[]
for d,ds,fs in os.walk(base):
 ds[:]=[x for x in ds if x not in {'bin','obj','.godot','.git','build-artifacts','node_modules'}]
 for n in fs:
  p=Path(d)/n;rel=p.relative_to(base).as_posix()
  if rel.startswith('client/assets/maps/'):continue
  assert not p.is_symlink();dst=S/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst);rows[rel]={'path':rel,'source':str(p),'sha256':sha(p),'bytes':p.stat().st_size}
rel='server-business/Online/New_ConfiguredWorldHost.cs';p=hotfix/rel;shutil.copy2(p,S/rel);rows[rel]={'path':rel,'source':str(p),'sha256':sha(p),'bytes':p.stat().st_size}
for root in [B/'client/guide1206-destination/overlay',B/'ui-guide1206-destination/overlay']:
 for p in sorted((root/'client').rglob('*.cs')):
  rel=p.relative_to(root).as_posix();dst=S/rel;dst.parent.mkdir(parents=True,exist_ok=True);changes.append({'path':rel,'before':rows.get(rel),'after':sha(p)});shutil.copy2(p,dst);rows[rel]={'path':rel,'source':str(p),'sha256':sha(p),'bytes':p.stat().st_size}
assert len(changes)==9
for rel in rows:
 if not rel.startswith('client/') and (hotfix/rel).exists():assert sha(S/rel)==sha(hotfix/rel)
 if rel.endswith('.csproj'):assert sha(S/rel)==sha(base/rel)
assert sha(S/'server-business/Online/New_ConfiguredWorldHost.cs')=='b4295258a38e19730cd196e230a3d916597ce9146c73f6432fa275d172ed4725'
for n,v in [('inputs',list(rows.values())),('SOURCE_DIFF',{'baseHead':(H/'BASE_HEAD.txt').read_text().strip(),'base':str(base),'hotfixHost':str(hotfix),'changes':changes,'hostSourceUnchanged':True,'originalProjectsUnchanged':True,'copiedMapAssets':False,'copiedHostBinaries':False})]:(H/(n+'.json')).write_text(json.dumps(v,indent=2)+'\n')
print('Prepared',len(rows),'inputs',sum(r['bytes'] for r in rows.values()),'bytes')
