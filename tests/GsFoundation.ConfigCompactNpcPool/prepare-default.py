import pathlib,json,shutil,sys
root=pathlib.Path(sys.argv[1]);out=root/'runtime/gs-foundation/config-compact-npc-pool/acceptance';dst=root/'runtime/default-repo';repo=root/'runtime/dependency-repo';j=json.loads((out/'dependencies.json').read_text())
for row in j['files']+j['unchangedRegressions']:
 p=dst/row['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(repo/row['path'],p)
for src in (root/'tests/GsFoundation.ConfigCompactNpcPool').iterdir():
 if src.suffix in ['.cs','.csproj'] or src.name=='NuGet.Config':
  d=dst/src.relative_to(root);d.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,d)
print(dst)
