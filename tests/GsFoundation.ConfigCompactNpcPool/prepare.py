import pathlib,hashlib,json,shutil,sys,xml.etree.ElementTree as ET
base,root=map(pathlib.Path,sys.argv[1:]);dst=root/'runtime/dependency-repo';prior=root/'runtime/baseline-repo';rows=[];reg=[];done=set()
# A snapshot of the already-patched source is not a genuine old-output baseline.
for rel,pin in {
 'server/GS/ConfigNpcPool/Recovered_ConfigNpcPool.cs':'8077f7d4646463145c75398542a12d4ea640a3964bb0ce19a2046bebe18dce98',
 'server/GS/NpcPoolInitialization/Recovered_ColdNpcPool.cs':'0cee0792e68f5b72fcc8735a6895080ebdc8d79587d09124bcda589948d0e0a8'
}.items():
 if hashlib.sha256((base/rel).read_bytes()).hexdigest()!=pin:raise ValueError('Expected pinned old source; supply a pre-integration baseline snapshot: '+rel)
known={p.name:p for p in (base/'server/GS').glob('*/*.csproj')}
def copy(src,targets,record):
 rel=src.relative_to(base)
 for target in targets:
  d=target/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,d)
 record.append({'path':str(rel),'sha256':hashlib.sha256(src.read_bytes()).hexdigest()})
def project(name):
 p=known[name]
 if name in done:return
 done.add(name)
 sources=[f for f in sorted(p.parent.iterdir()) if f.suffix in ('.cs','.csproj')]
 for target in [dst,prior]:
  folder=target/p.parent.relative_to(base);folder.mkdir(parents=True,exist_ok=True)
  for old in folder.iterdir():
   if old.suffix in ('.cs','.csproj') and old.name not in {f.name for f in sources}:old.unlink()
 for f in sources:copy(f,[dst,prior],rows)
 tree=ET.parse(p)
 for e in tree.iter('ProjectReference'):
  ref=e.attrib['Include']
  if ref.startswith('$(') and ref.endswith(')'):
   values=[v.text for v in tree.iter(ref[2:-1]) if v.text];assert values;ref=values[-1]
  project(ref.replace('\\','/').split('/')[-1])
project('GsFoundation.ConfigNpcPool.csproj')
reg_names=['ConfigNpcPool','NpcPoolInitialization','NpcBlockMaterialization','NpcFreshConstruction','ActorPool','NpcEntityPrefixIntegration','NpcIdentityStore','NpcCompactRuntime','NpcCapacity2000Override','Configuration','Files']
for name in reg_names:
 folder=base/'tests'/('GsFoundation.'+name)
 for f in sorted(folder.iterdir()):
  if f.suffix in ('.cs','.csproj') or f.name=='reference-vectors.json':copy(f,[dst,prior],reg)
 p=next(folder.glob('*.csproj'))
 for e in ET.parse(p).iter('None'):
  copy((p.parent/e.attrib['Include']).resolve(),[dst,prior],reg)
for module,name in [('config-npc-pool','ConfigNpcPool'),('npc-pool-initialization','NpcPoolInitialization')]:
 for rel in ['docs/gs-foundation/'+module+'/evidence/elf-witness.json','tests/GsFoundation.'+name+'/verify-source.py']:
  copy(base/rel,[dst,prior],reg)
for rel in ['server/config/gs-npc-capacity-2000/settings/game_setting.ini','server/config/gs-npc-capacity-2000/profile.json']:copy(base/rel,[dst,prior],reg)
changes=[]
for rel in ['server/GS/ConfigNpcPool/Recovered_ConfigNpcPool.cs','server/GS/NpcPoolInitialization/Recovered_ColdNpcPool.cs']:
 src=root/rel;old=base/rel;changes.append({'path':rel,'beforeSha256':hashlib.sha256(old.read_bytes()).hexdigest(),'afterSha256':hashlib.sha256(src.read_bytes()).hexdigest()});shutil.copy2(src,dst/rel)
out=root/'runtime/gs-foundation/config-compact-npc-pool/acceptance';out.mkdir(parents=True,exist_ok=True)
(out/'dependencies.json').write_text(json.dumps({'files':sorted(rows,key=lambda r:r['path']),'unchangedRegressions':reg,'sourceChanges':changes},indent=2)+'\n')
print(dst)
