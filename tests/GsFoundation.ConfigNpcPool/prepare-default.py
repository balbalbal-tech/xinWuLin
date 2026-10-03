import pathlib,json,hashlib,shutil,sys
root=pathlib.Path(sys.argv[1]);out=root/'runtime/gs-foundation/config-npc-pool/acceptance';dst=root/'runtime/default-repo'
for row in json.loads((out/'dependencies.json').read_text())['files']:
 src=root/'runtime/dependency-repo'/row['path'];assert hashlib.sha256(src.read_bytes()).hexdigest()==row['sha256'];p=dst/row['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p)
for folder in ['server/GS/ConfigNpcPool','tests/GsFoundation.ConfigNpcPool']:
 for src in (root/folder).iterdir():
  if src.suffix in ['.cs','.csproj'] or src.name=='NuGet.Config':
   p=dst/src.relative_to(root);p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p)
print(dst)
