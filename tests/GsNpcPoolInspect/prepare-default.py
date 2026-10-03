import pathlib,shutil,json,sys
root=pathlib.Path(sys.argv[1]);repo=root/'runtime/dependency-repo';dst=root/'runtime/default-repo';out=root/'runtime/gs-foundation/npc-pool-cli/acceptance';j=json.loads((out/'dependencies.json').read_text())
for row in j['files']:
 p=dst/row['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(repo/row['path'],p)
for src in (root/'tools/GsNpcPoolInspect').iterdir():
 if src.suffix in ['.cs','.csproj']:
  p=dst/src.relative_to(root);p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p)
print(dst)
