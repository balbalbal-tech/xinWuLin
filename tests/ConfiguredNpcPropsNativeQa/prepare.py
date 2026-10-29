"""Developer QA private stage only. Never edits the repository or runs Godot."""
import argparse,json,hashlib,shutil
from xml.sax.saxutils import escape
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--repo',required=True);p.add_argument('--product-bin',required=True);p.add_argument('--work',required=True);p.add_argument('--godot-nupkgs',required=True);a=p.parse_args()
repo=Path(a.repo).resolve();dll=Path(a.product_bin).resolve();work=Path(a.work).resolve();here=Path(__file__).resolve().parent
if work.exists():raise SystemExit('Use a fresh private work directory')
work.mkdir(parents=True);(work/'QA').mkdir()
(work/'NuGet.Config').write_text('<configuration><packageSources><clear/><add key="godot-local" value="'+escape(str(Path(a.godot_nupkgs).resolve()),{'"':'&quot;'})+'"/></packageSources></configuration>')
for n in ('NpcPropsEntry.csproj','project.godot','npc-props-rows.json','ordered-checks.json','expected.json'):shutil.copyfile(here/n,work/n)
for n in ('NpcPropsEntry.cs','NpcPropsOwnerProbe.cs','NpcPropsEntry.tscn'):shutil.copyfile(here/n,work/'QA'/n)
base=repo/'client/assets/characters';queue={}
for name in ('monster_10189','monster_10051','wea_npc_10202_hammer','wea_monster_10051_box','wea_monster_10051_knife','npc_10100'):
 f=base/(name+'.gltf');j=json.loads(f.read_text());queue[f]=Path('assets/characters')/f.name
 for k in ('buffers','images'):
  for x in j.get(k,[]):
   uri=x.get('uri','')
   if not uri or uri.startswith('data:'):continue
   source=(base/uri).resolve()
   if not source.is_relative_to(base.resolve()):raise ValueError('Asset URI escapes characters')
   queue[source]=Path('assets/characters')/uri
queue[base/'manifest.json']=Path('assets/characters/manifest.json');queue[repo/'client/assets/fonts/simhei.ttf']=Path('assets/fonts/simhei.ttf')
for src,dest in queue.items():(work/dest).parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,work/dest)
names=['Jianxia2.Client','Jianxia2.Shared','MobileWorldProtocol','MobileAttributeProtocol']
(work/'assembly-pins.json').write_text(json.dumps([{'name':n,'sha256':hashlib.sha256((dll/(n+'.dll')).read_bytes()).hexdigest()}for n in names],indent=2)+'\n')
print('Prepared only:',work)
