import pathlib, subprocess, sys, json, hashlib, xml.etree.ElementTree as E
root = pathlib.Path(__file__).resolve().parents[2]
stage = pathlib.Path(sys.argv[1])
subprocess.run([sys.executable, str(root / 'tests/RebindGuideDialogueNative/prepare.py'), str(stage), '--assets', sys.argv[2]], check=True)
# Keep the established original assets, engine entry, and actual native input helpers.
old = (stage / 'Probe.cs').read_text()
helpers = old[old.index(' async Task WaitUi('):old.index('\nasync Task Run(string[] args)')]
source = root / 'tests/RebindUnifiedPresentation/Program.cs'
s = source.read_text()
a = s.index('string repo='); b = s.index('sealed class Clock:')
usings, body, tail = s[:a], s[a:b], s[b:]
needle = 'using var lifetime=new NewRebindTaskSessionLifetime(exchange);'
assert needle in body
body = body.replace(needle, needle + '\nvar view=new NewRebindGuideDialogueView();AddChild(view);view.Bind(lifetime);\nvar taskView=new NewRebindSourceTaskEntry();AddChild(taskView);taskView.Bind(lifetime.Tasks);')
needle = 'Check("original task adapter reads actual Active",lifetime.Tasks.IsCurrent(shown)&&shown.ConditionText.Contains("已接取"));'
assert needle in body
body = body.replace(needle, needle + '\nawait ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check("original task form mounted on unified exchange",Desc(taskView).Any(n=>n.Name=="NewSourceTaskForm"));')
needle = 'Check("explicit contact reopens after movement",await Round(()=>lifetime.BeginDialogueAsync(quest,source.Publisher.Identity.EntityId,stop.Token)));'
assert needle in body
body = body.replace(needle, needle + '''
  await Run(()=>view.DismissAsync(stop.Token));
  Check("native dismissal cancels on unified receiver",lifetime.LastDialogueOutcome==NewRebindGuideCode.Cancelled);
  view.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  Check("freeing detached native dialogue preserves unified receiver",selected.Current.Sequence>0);
  view=new NewRebindGuideDialogueView();AddChild(view);view.Bind(lifetime);
  Check("native dialogue reopens on same connection",await Round(()=>lifetime.BeginDialogueAsync(quest,source.Publisher.Identity.EntityId,stop.Token)));
''')
needle = 'Check("actual lifetime ACK",await Round(()=>lifetime.ConfirmDialogueAsync(display,stop.Token)));'
assert needle in body
body = body.replace(needle, '''await ClickConfirm(view);Check("native page cannot double queue",!await lifetime.ConfirmDialogueAsync(display,stop.Token));Check("native ACK uses single receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>lifetime.Dialogue is{Waiting:false});Check("actual native lifetime ACK",lifetime.LastDialogueOutcome==NewRebindGuideCode.Acknowledged);''')
needle = 'Check("same receiver explicit acceptance",await Round(()=>lifetime.ConfirmDialogueAsync(accept,stop.Token))&&lifetime.LastDialogueOutcome==NewRebindGuideCode.Applied);'
assert needle in body
body = body.replace(needle, '''await ClickConfirm(view);Check("native Accept uses single receiver",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>lifetime.Dialogue is null);Check("same receiver native explicit acceptance",lifetime.LastDialogueOutcome==NewRebindGuideCode.Applied);''')
body = body.replace('ACTUAL_UNIFIED_PRESENTATION_AND_MOVEMENT','ACTUAL_NATIVE_UNIFIED_PRESENTATION_AND_MOVEMENT')
probe = 'using Godot;using Jianxia2.Client.UI;using Environment=System.Environment;\n' + usings + '\npublic partial class Probe:Node{public override async void _Ready(){try{await Run(OS.GetCmdlineUserArgs());GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}\n' + helpers + '\nasync Task Run(string[] args){\n' + body + '\n}}\n' + tail
(stage / 'Probe.cs').write_text(probe)
project = E.parse(root / 'tests/RebindUnifiedPresentation/Test.csproj')
project.getroot().set('Sdk','Godot.NET.Sdk/4.6.3')
for el in project.findall('.//OutputType'): el.text = 'Library'
for el in project.findall('.//Compile'):
    value = el.get('Include'); el.set('Include', 'Probe.cs' if value == 'Program.cs' else str((source.parent / value).resolve()))
for el in project.findall('.//ProjectReference'): el.set('Include', str((source.parent / el.get('Include')).resolve()))
# Retain only the original native view closure, avoiding duplicate business types.
oldproject = E.parse(stage / 'NativeDialogue.csproj')
includes = {el.get('Include') for el in project.findall('.//Compile')}
group = E.SubElement(project.getroot(), 'ItemGroup')
for el in oldproject.findall('.//Compile'):
    path = el.get('Include')
    if (('/client/UI/' in path or '/client/World/' in path) and path not in includes):
        E.SubElement(group, 'Compile', Include=path); includes.add(path)
for name in ['client/UI/NewSourceTaskFormView.cs','client/UI/NewRebindSourceTaskEntry.cs']:
    path = str(root / name)
    if path not in includes: E.SubElement(group, 'Compile', Include=path)
project.write(stage / 'NativeDialogue.csproj', encoding='unicode')
manifest = {'base_fixture_sha256':hashlib.sha256(source.read_bytes()).hexdigest(), 'generated_probe_sha256':hashlib.sha256(probe.encode()).hexdigest(), 'sources':{str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for pattern in ['client/Business/*Rebind*.cs','client/UI/*Rebind*.cs'] for f in root.glob(pattern)}}
(stage / 'manifest.json').write_text(json.dumps(manifest, indent=2)+'\n')
print('PREPARED_ORIGINAL_NATIVE_UNIFIED_PRESENTATION_NO_DEFAULT_ENTRY')
