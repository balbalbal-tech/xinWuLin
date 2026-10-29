"""Prepare a private native QA project. Does not start Godot or modify product files."""
import argparse,hashlib,json,pathlib,shutil
p=argparse.ArgumentParser();p.add_argument('--repository',required=True);p.add_argument('--client-dll-directory',required=True);p.add_argument('--output',required=True);p.add_argument('--case',choices=['npc','multi'],required=True);a=p.parse_args()
here=pathlib.Path(__file__).resolve().parent;repo=pathlib.Path(a.repository).resolve();dll=pathlib.Path(a.client_dll_directory).resolve();out=pathlib.Path(a.output).resolve()
if out.exists():raise SystemExit('Output must be a fresh directory; no save or evidence replacement')
refs=['Jianxia2.Client','Jianxia2.Shared','MobileWorldProtocol','MobileAttributeProtocol'];pins=[]
for n in refs:
 f=dll/(n+'.dll');pins.append({'name':n,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
assets=json.loads((here/'asset-inputs.json').read_text())
for row in assets:
 f=repo/'client'/row['path'];b=f.read_bytes()
 if len(b)!=row['bytes'] or hashlib.sha256(b).hexdigest()!=row['sha256']:raise SystemExit('QA input differs: '+str(f))
out.mkdir(parents=True)
for f in here.rglob('*'):
 if f.is_file() and f.suffix in ['.cs','.csproj','.json','.tscn']:
  target=out/f.relative_to(here);target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,target)
for row in assets:
 target=out/row['path'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/'client'/row['path'],target)
(out/'assembly-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
scene='NpcIdleOwnerProbe' if a.case=='npc' else 'MultiSkinActorProbe'
(out/'project.godot').write_text('config_version=5\n[application]\nconfig/name="ConfiguredSourceNpcNativeQa"\nrun/main_scene="res://QA/'+scene+'.tscn"\nconfig/features=PackedStringArray("4.6", "C#", "GL Compatibility")\n[dotnet]\nproject/assembly_name="ConfiguredSourceNpcNativeQa"\n[rendering]\nrenderer/rendering_method="gl_compatibility"\n')
print('Prepared only. Build with -p:ClientDllDirectory='+str(dll)+' then use the matching Godot 4.6.3 Mono executable. QA pins are not production eligibility gates.')
