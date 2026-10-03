import pathlib,json,hashlib,shutil,sys
root=pathlib.Path(sys.argv[1]);out=root/'runtime/gs-foundation/npc-pool-initialization/acceptance';dst=root/'runtime/default-repo'
rows=json.loads((out/'dependencies.json').read_text())['files']
for row in rows:
 src=root/'runtime/dependency-repo'/row['path']
 if row['path']!='server/GS/NpcBlockMaterialization/New_OwnedNpcBlocks.cs':assert hashlib.sha256(src.read_bytes()).hexdigest()==row['sha256']
 p=dst/row['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p)
for folder in ['server/GS/NpcBlockMaterialization','server/GS/NpcPoolInitialization','tests/GsFoundation.NpcPoolInitialization']:
 for src in (root/folder).iterdir():
  if src.suffix in ['.cs','.csproj'] or src.name=='NuGet.Config':
   p=dst/src.relative_to(root);p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p)
print(dst)
