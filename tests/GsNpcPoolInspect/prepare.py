import pathlib,shutil,json,hashlib,sys,xml.etree.ElementTree as ET
base,root=map(pathlib.Path,sys.argv[1:]);dst=root/'runtime/dependency-repo';rows=[];tests=[];done=set();known={p.name:p for p in (base/'server/GS').glob('*/*.csproj')}
def cp(src,record):
 rel=src.relative_to(base);p=dst/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,p);record.append({'path':str(rel),'sha256':hashlib.sha256(src.read_bytes()).hexdigest()})
def project(name):
 if name in done:return
 done.add(name);p=known[name]
 for src in sorted(p.parent.iterdir()):
  if src.suffix in ['.cs','.csproj']:cp(src,rows)
 tree=ET.parse(p)
 for item in tree.iter('ProjectReference'):
  ref=item.attrib['Include']
  if ref.startswith('$(')and ref.endswith(')'):ref=[v.text for v in tree.iter(ref[2:-1]) if v.text][-1]
  project(ref.replace('\\','/').split('/')[-1])
project('GsFoundation.ConfigNpcPool.csproj');project('Recovered.GsBootstrap.csproj')
for folder in ['tools/GsConfigInspect','tests/GsFoundation.Bootstrap','tests/GsConfig.MapInspection','tests/GsConfig.NpcInspection','tests/GsConfig.ScriptInspection','tests/GsConfig.PointInspection','tests/GsConfig.LayoutInspection','tests/GsConfig.OwnedMemberInspection']:
 for src in sorted((base/folder).iterdir()):
  if src.is_file() and src.suffix in ['.cs','.csproj','.py','.sh','.json','.Config']:cp(src,tests)
# The historical CLI oracle reads these already-published data/tool modules, never original native code.
for folder in ['tools/gs_region_grid','tools/gs_maps']:
 for src in sorted((base/folder).rglob('*.py')):cp(src,tests)
for rel in ['server/config/gs-npc-capacity-2000/settings/game_setting.ini','server/config/gs-npc-capacity-2000/profile.json']:cp(base/rel,tests)
cp(base/'docs/gs-foundation/pak/gs_pak.py',tests)
out=root/'runtime/gs-foundation/npc-pool-cli/acceptance';out.mkdir(parents=True,exist_ok=True);(out/'dependencies.json').write_text(json.dumps({'files':rows,'unchangedCliTestsAndInputs':tests},indent=2)+'\n');print(dst)
