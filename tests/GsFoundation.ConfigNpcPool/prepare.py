import pathlib,hashlib,json,re,shutil,sys,xml.etree.ElementTree as ET
base,root=map(pathlib.Path,sys.argv[1:]);dst=root/'runtime/dependency-repo';dst.mkdir(parents=True,exist_ok=True);rows=[]
known={p.name:p for p in (base/'server/GS').glob('*/*.csproj')};done=set()
def project(name):
 p=known[name];folder=p.parent
 if folder.name in done:return
 done.add(folder.name)
 sources=[f for f in sorted(folder.iterdir()) if f.suffix in ('.cs','.csproj')]
 target_folder=dst/folder.relative_to(base);target_folder.mkdir(parents=True,exist_ok=True)
 for old in target_folder.iterdir():
  if old.suffix in ('.cs','.csproj') and old.name not in {f.name for f in sources}:old.unlink()
 for f in sources:
  if f.suffix in ('.cs','.csproj'):
   rel=f.relative_to(base);d=dst/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(f,d);rows.append({'path':str(rel),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
 tree=ET.parse(p)
 for e in tree.iter('ProjectReference'):
  ref=e.attrib['Include']
  if ref.startswith('$(') and ref.endswith(')'):
   prop=ref[2:-1];values=[v.text for v in tree.iter(prop) if v.text]
   assert values,(p,ref);ref=values[-1]
  project(ref.replace('\\','/').split('/')[-1])
project('GsFoundation.NpcPoolInitialization.csproj');project('Recovered.GsConfiguration.csproj');project('Recovered.GsFiles.csproj')
reg=[]
for name in ['ActorPool','NpcFreshConstruction','NpcBlockMaterialization','NpcPoolInitialization','NpcEntityPrefixIntegration','NpcIdentityStore','Configuration','Files']:
 folder=base/'tests'/('GsFoundation.'+name)
 for f in sorted(folder.iterdir()):
  if f.suffix not in ('.cs','.csproj') and not(name=='Configuration' and f.name=='reference-vectors.json'):continue
  rel=f.relative_to(base);d=dst/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(f,d);reg.append({'path':str(rel),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
 p=next(folder.glob('*.csproj'))
 for e in ET.parse(p).iter('None'):
  src=(p.parent/e.attrib['Include']).resolve();rel=src.relative_to(base.resolve());d=dst/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,d);reg.append({'path':str(rel),'sha256':hashlib.sha256(src.read_bytes()).hexdigest()})
out=root/'runtime/gs-foundation/config-npc-pool/acceptance';out.mkdir(parents=True,exist_ok=True)
(out/'dependencies.json').write_text(json.dumps({'files':sorted(rows,key=lambda r:r['path']),'unchangedRegressions':reg},indent=2)+'\n')
print(dst)
