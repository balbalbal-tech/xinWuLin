from pathlib import Path
import hashlib,json,shutil,sys,xml.etree.ElementTree as E
repo=Path('/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108');base=repo.parent;stage=Path(sys.argv[1]);assert not stage.exists();assert shutil.disk_usage(base).free>=2415919104
stage.mkdir();here=repo/'tests/SourceActorGroundPlacement'
shared=base/'main-integration-validation-20261109/map-options-union/build/Jianxia2.Shared/bin/Debug/net8.0/Jianxia2.Shared.dll'
ground=repo/'client/assets/maps/10001_wulingmeng/ground.json.gz'
catalog=repo/'config/configured-world/maps.NEW168-170.v1.json'
assert hashlib.sha256(shared.read_bytes()).hexdigest()=='ba093232b3f5a71df671d9f96d8e4ecc23b254cdbc748f3baca3f6a1842961e6'
assert hashlib.sha256(ground.read_bytes()).hexdigest()=='fe3d75582ebdb9d98ef11d6394bf16c30ac406473abdaca808f07611a0d3d7f9'
assert hashlib.sha256(catalog.read_bytes()).hexdigest()=='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8'
sources=[repo/'client/World/SourceActorGroundPlacement.cs',repo/'client/World/SourceGroundSampler.cs',here/'Probe.cs']
shutil.copy2(here/'Probe.cs',stage/'Probe.cs')
p=E.Element('Project',Sdk='Godot.NET.Sdk/4.6.3');props=E.SubElement(p,'PropertyGroup')
for k,v in {'TargetFramework':'net8.0','ImplicitUsings':'enable','Nullable':'enable','TreatWarningsAsErrors':'true','EnableDefaultCompileItems':'false'}.items():E.SubElement(props,k).text=v
group=E.SubElement(p,'ItemGroup');E.SubElement(group,'Reference',Include='Jianxia2.Shared',HintPath=str(shared))
E.SubElement(group,'Compile',Include=str(stage/'Probe.cs'))
for src in sources[:2]:E.SubElement(group,'Compile',Include=str(src))
E.ElementTree(p).write(stage/'GroundPlacement.csproj',encoding='unicode')
(stage/'project.godot').write_text('config_version=5\n[application]\nconfig/name="Source ground placement contract"\nrun/main_scene="res://Probe.tscn"\n[dotnet]\nproject/assembly_name="GroundPlacement"\n[rendering]\nrenderer/rendering_method="gl_compatibility"\n')
(stage/'Probe.tscn').write_text('[gd_scene load_steps=2 format=3]\n[ext_resource type="Script" path="res://Probe.cs" id="1"]\n[node name="Probe" type="Node"]\nscript = ExtResource("1")\n')
pins={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources+[shared,ground,catalog,Path(__file__),Path(__file__).with_name('run.sh'),here/'prepare.py',here/'run.sh',repo/'client/World/MapLoader.ActorGroundPlacement.cs',repo/'client/World/MapLoader.cs']}
(stage/'pins.json').write_text(json.dumps({'files':pins,'bridge':'static review only; no MapLoader full render or TLS epoch proof'},indent=2)+'\n')
print(stage)
