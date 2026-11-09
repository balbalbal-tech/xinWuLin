from pathlib import Path
import hashlib,json,shutil,sys,glob,xml.etree.ElementTree as ET
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
old=json.loads((stage/'dialogue-dismiss-manifest.json').read_text());assert h(stage/'Probe.cs')==old['sources'][str(stage/'Probe.cs')]
snap=stage/'before-queued-coordinator-20261109';assert not snap.exists();snap.mkdir()
for n in ['Probe.cs','NativeTask.csproj','dialogue-dismiss-manifest.json','project.godot']:shutil.copy2(stage/n,snap/(n+'.saved'))
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();start=base.index('string repo=');body=base[start:base.index('using var directory=')]+(here/'Body.cs.txt').read_text()
program='using Godot;\n'+base[:start]+'''public partial class Probe:Node
{
 public override async void _Ready(){try{await Run(new[]{System.Environment.GetEnvironmentVariable("COORDINATOR_REPO")!,System.Environment.GetEnvironmentVariable("COORDINATOR_FRESH")!});GetTree().Quit();}catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}}
 async Task Run(string[] args){
'''+body+'\n}\n}\n'+base[base.index('sealed class Clock:'):].replace('Environment.TickCount64','System.Environment.TickCount64');(stage/'Probe.cs').write_text(program)
project=ET.parse(repo.parent/'task-queued-inspect-stage-03-20261108/Test.csproj');project.getroot().set('Sdk','Godot.NET.Sdk/4.6.3')
for el in project.findall('.//AssemblyName'):el.text='Jianxia2.BusinessHost.Tests'
for el in project.findall('.//OutputType'):el.text='Library'
for group in project.getroot():
 for el in list(group):
  if el.tag=='Compile':
   value=el.get('Include','')
   if value=='Program.cs':el.set('Include','Probe.cs')
   elif any(t in value for t in ['RebindTaskReadErrorFeedback/Stubs.cs','/UI/NewRebindSourceTaskEntry.cs']):group.remove(el)
group=ET.SubElement(project.getroot(),'ItemGroup')
for name in ['NewRebindQueuedSessionCoordinator.cs','NewRebindQueuedSessionRoot.cs']:ET.SubElement(group,'Compile',Include=str(repo/'client/Business'/name))
project.write(stage/'NativeTask.csproj',encoding='unicode');(stage/'project.godot').write_text((stage/'project.godot').read_text().replace('project/assembly_name="NativeTask"','project/assembly_name="Jianxia2.BusinessHost.Tests"'));sources={}
for el in project.findall('.//Compile'):
 for name in glob.glob(str(stage/el.get('Include'))):sources[name]=h(Path(name))
(stage/'coordinator-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':old['old_logs'],'assets':old['assets'],'assemblies':old['assemblies']},indent=2)+'\n');assert not (stage/'coordinator-fresh-root-20261109').exists();print('PREPARED_REAL_GODOT_TLS_QUEUED_COORDINATOR')
