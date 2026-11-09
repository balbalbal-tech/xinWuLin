from pathlib import Path
import hashlib,json,shutil,sys,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
old=json.loads((stage/'host-entry-r3-manifest.json').read_text());assert h(stage/'Probe.cs')==old['sources'][str(stage/'Probe.cs')]
snap=stage/'before-unified-host-listener-20261109';assert not snap.exists();snap.mkdir()
for n in ['Probe.cs','NativeTask.csproj','host-entry-r3-manifest.json','project.godot']:shutil.copy2(stage/n,snap/(n+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();start=base.index('string repo=');body=base[start:base.index('using var directory=')]+(here/'Body.cs.txt').read_text()
program='using Godot;\n'+base[:start]+'''public partial class Probe:Node
{
 public override async void _Ready(){try{await Run(new[]{System.Environment.GetEnvironmentVariable("COORDINATOR_REPO")!,System.Environment.GetEnvironmentVariable("COORDINATOR_FRESH")!});GetTree().Quit();}catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}}
 async Task Run(string[] args){
'''+body+'\n}\n}\n'+base[base.index('sealed class Clock:'):].replace('Environment.TickCount64','System.Environment.TickCount64');(stage/'Probe.cs').write_text(program)
project=ET.parse(stage/'NativeTask.csproj');ET.SubElement(ET.SubElement(project.getroot(),'ItemGroup'),'Compile',Include=str(repo/'server-business/Online/SourceItems/NewRebindUnifiedHostLaunch.cs'));project.write(stage/'NativeTask.csproj',encoding='unicode');sources={}
for el in project.findall('.//Compile'):
 for name in glob.glob(str(stage/el.get('Include'))):sources[name]=h(Path(name))
(stage/'host-listener-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':old['old_logs'],'assets':old['assets'],'assemblies':old['assemblies']},indent=2)+'\n');assert not (stage/'host-listener-fresh-root-20261109').exists();print('PREPARED_REAL_HOST_LISTENER')
