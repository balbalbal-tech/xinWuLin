from pathlib import Path
import hashlib,json,shutil,sys,xml.etree.ElementTree as E
repo=Path(__file__).resolve().parents[2];base=repo.parent;stage=Path(sys.argv[1]);assert not stage.exists();assert shutil.disk_usage(base).free>=2415919104
stage.mkdir();here=Path(__file__).parent
shared=base/'npc-skill-slot-audit-publication-20261108/tests/FieldPresentationAbi/shared-output/Jianxia2.Shared.dll'
ground=base/'npc-journal-selection-20261108/client/assets/maps/10001_wulingmeng/ground.json.gz'
catalog=base/'npc-journal-selection-20261108/config/configured-world/maps.NEW168-170.v1.json'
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
pins={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources+[shared,ground,catalog,here/'prepare.py',here/'run.sh',repo/'client/World/MapLoader.ActorGroundPlacement.cs',repo/'client/World/MapLoader.cs']}
(stage/'pins.json').write_text(json.dumps({'files':pins,'bridge':'static review only; no MapLoader full render or TLS epoch proof'},indent=2)+'\n')
print(stage)
