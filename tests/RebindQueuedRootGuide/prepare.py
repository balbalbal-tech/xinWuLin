from pathlib import Path
import json,hashlib,shutil,sys,xml.etree.ElementTree as E,glob
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);here=Path(__file__).parent;h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2415919104
snap=stage/'before-independent-root-guide-20261109';assert not snap.exists();snap.mkdir()
for name in ['Probe.cs','NativeTask.csproj','project.godot','client-scene-manifest.json','NewRebindTaskClientScene.cs','NewRebindTaskClient.tscn']:shutil.copy2(stage/name,snap/name)
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
# Reuse the successful queued-selector source closure, not the failed login scene project.
old=json.loads((repo/'docs/qa/rebind-queued-task-selector-20261109/queued-selector-r3-manifest.json').read_text())
project=E.parse(repo/'docs/qa/rebind-queued-task-selector-20261109/r2-NativeTask.csproj.saved')
for group in project.getroot():
 for el in list(group):
  if el.tag=='Compile':group.remove(el)
group=E.SubElement(project.getroot(),'ItemGroup');paths=set(old['sources']);paths.discard(str(stage/'Probe.cs'));paths.discard(str(repo/'client/Business/NewRebindQueuedSessionRoot.cs'))
paths.update(str(repo/p) for p in ['client/Business/NewRebindQueuedSessionRoot.Guide.cs','client/Business/NewRebindQueuedGuideExchange.cs','client/Business/NewRebindTaskTlsLobbyClient.QueuedGuide.cs','client/UI/NewRebindGuideDialogueView.cs','client/UI/NewRebindGuideDialogueView.Lifetime.cs','client/UI/NewQuest1201ConditionAssets.cs'])
# Isolate the unrelated unvalidated scene-only accessor from this exact root candidate.
root=(repo/'client/Business/NewRebindQueuedSessionRoot.cs').read_text();root=root.replace(' internal bool IsRetired=>retired;\n','');(stage/'RootGuide.cs').write_text(root)
paths.update([str(stage/'RootGuide.cs'),str(stage/'Probe.cs')]);assert not any('NewRebindTaskClient' in p for p in paths)
for p in sorted(paths):E.SubElement(group,'Compile',Include=p)
project.write(stage/'NativeTask.csproj',encoding='unicode')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();start=base.index('string repo=');body=base[start:base.index('var pages=service.Begin1267')]+(here/'Body.cs.txt').read_text()
program='using Godot;\nusing Jianxia2.Client.UI;\n'+base[:start]+'''public partial class Probe:Node
{
 public override async void _Ready(){try{await Run(new[]{System.Environment.GetEnvironmentVariable("COORDINATOR_REPO")!,System.Environment.GetEnvironmentVariable("COORDINATOR_FRESH")!});GetTree().Quit();}catch(Exception error){GD.PrintErr(error);GetTree().Quit(1);}}
 async Task Run(string[] args){
'''+body+'\n}\n}\n'+base[base.index('sealed class Clock:'):].replace('Environment.TickCount64','System.Environment.TickCount64');(stage/'Probe.cs').write_text(program)
sources={p:h(Path(p)) for p in paths};(stage/'root-guide-manifest.json').write_text(json.dumps({'sources':sources,'old_logs':old['old_logs'],'assets':old['assets'],'assemblies':old['assemblies'],'preserved_failed_scene':{p.name:h(p) for p in snap.iterdir()},'excluded_scene_only_accessor':'internal bool IsRetired=>retired;'},indent=2)+'\n')
print('PREPARED_INDEPENDENT_ROOT_GUIDE_NOT_LOGIN_SCENE',len(sources))
