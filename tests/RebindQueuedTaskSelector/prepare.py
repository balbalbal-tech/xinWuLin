from pathlib import Path
import hashlib,json,shutil,sys,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
boundary=len(sys.argv)>2 and sys.argv[2]=='--boundary';previous='queued-selector-manifest.json' if boundary else 'host-listener-r3-manifest.json'
fresh_names=[f'queued-selector-boundary-{case}-fresh-20261109' for case in ['before-ready','default','owner-loss']] if boundary else ['queued-selector-fresh-root-20261109']
assert all(not (stage/name).exists() for name in fresh_names)
old=json.loads((stage/previous).read_text());assert h(stage/'Probe.cs')==old['sources'][str(stage/'Probe.cs')]
snap=stage/('before-queued-selector-boundaries-20261109' if boundary else 'before-queued-task-selector-20261109');assert not snap.exists();snap.mkdir()
for n in ['Probe.cs','NativeTask.csproj',previous,'project.godot']:shutil.copy2(stage/n,snap/(n+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();start=base.index('string repo=');body=base[start:base.index('using var directory=')]+(here/('BoundaryBody.cs.txt' if boundary else 'Body.cs.txt')).read_text()
program='using Godot;\n'+base[:start]+'''public partial class Probe:Node
{
 public override async void _Ready(){try{await Run(new[]{System.Environment.GetEnvironmentVariable("COORDINATOR_REPO")!,System.Environment.GetEnvironmentVariable("COORDINATOR_FRESH")!});GetTree().Quit();}catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}}
 async Task Run(string[] args){
'''+body+'\n}\n}\n'+base[base.index('sealed class Clock:'):].replace('Environment.TickCount64','System.Environment.TickCount64');(stage/'Probe.cs').write_text(program)
project=ET.parse(stage/'NativeTask.csproj');group=ET.SubElement(project.getroot(),'ItemGroup')
existing={p for el in project.findall('.//Compile') for p in glob.glob(str(stage/el.get('Include')))}
for pattern in ['client/Business/INewRebindTaskPresentation.cs','client/UI/NewRebindTaskSelectorView.cs','client/UI/NewRebindSourceTaskEntry.cs','client/UI/NewSourceTaskFormView.cs','client/UI/SourceUiResourceAssets.cs','client/World/AssetFile.cs','client/UI/SourcePrefabView*.cs','client/UI/SourceUiPngInput.cs','client/UI/SourceScrollRegion*.cs','client/UI/Ui.cs','client/UI/SourceFonts.cs','client/UI/SourceIcons.cs']:
 for path in repo.glob(pattern):
  if str(path) not in existing:ET.SubElement(group,'Compile',Include=str(path));existing.add(str(path))
# Compile the narrow production UI dependencies; do not reference a second All31Registry via Client.dll.
project.write(stage/'NativeTask.csproj',encoding='unicode');sources={}
for el in project.findall('.//Compile'):
 for name in glob.glob(str(stage/el.get('Include'))):sources[name]=h(Path(name))
(stage/('queued-selector-boundary-manifest.json' if boundary else 'queued-selector-manifest.json')).write_text(json.dumps({'sources':sources,'old_logs':old['old_logs'],'assets':old['assets'],'assemblies':old['assemblies']},indent=2)+'\n');print('PREPARED_QUEUED_SELECTOR')
