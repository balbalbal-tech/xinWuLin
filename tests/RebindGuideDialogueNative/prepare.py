import pathlib,shutil,json,hashlib,argparse,xml.etree.ElementTree as E
p=argparse.ArgumentParser();p.add_argument('stage',type=pathlib.Path);p.add_argument('--assets',type=pathlib.Path);a=p.parse_args();root=pathlib.Path(__file__).resolve().parents[2];here=pathlib.Path(__file__).resolve().parent
if a.stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(a.stage.parent).free<2*1024**3+256*1024**2:raise ValueError('disk_reserve')
a.stage.mkdir();(a.stage/'assemblies').mkdir()
for name in ['project.godot','Probe.tscn']:shutil.copyfile(here/name,a.stage/name)
for folder in ['ui/source','fonts']:shutil.copytree((a.assets or root/'client/assets')/folder,a.stage/'assets'/folder,ignore=shutil.ignore_patterns('*.import'))
for name in ['user-data','user-config','user-cache']:(a.stage/name).mkdir();(a.stage/name/'.gdignore').touch()
source=root/'tests/RebindGuideDialogue/Program.cs';s=source.read_text();i=s.index('string repo=');j=s.index('sealed class Clock:');usings=s[:i];body=s[i:j];tail=s[j:]
body=body.replace('using var dialogueOwner=new NewRebindGuideDialogueController(selected);','using var dialogueOwner=new NewRebindGuideDialogueController(selected);var view=new NewRebindGuideDialogueView();AddChild(view);view.Bind(dialogueOwner);')
old='var pending=route.ProcessNextAsync(stop.Token);var confirmation=dialogueOwner.ConfirmAsync(display,stop.Token);Check("pending dialogue cannot double-send",dialogueOwner.Current!.Waiting&&!await dialogueOwner.ConfirmAsync(display,stop.Token));Check("actual page ACK completes",await confirmation&&await pending);'
new='await ClickConfirm(view);Check("pending original control cannot double-send",dialogueOwner.Current!.Waiting&&!await dialogueOwner.ConfirmAsync(display,stop.Token));Check("actual control frame handled",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>dialogueOwner.Current is{Waiting:false});Check("actual page ACK completes",dialogueOwner.LastOutcome==NewRebindGuideCode.Acknowledged);'
assert old in body;body=body.replace(old,new)
old='var accepting=route.ProcessNextAsync(stop.Token);Check("explicit final control accepts via real client",await dialogueOwner.ConfirmAsync(accept,stop.Token)&&await accepting&&dialogueOwner.LastOutcome==NewRebindGuideCode.Applied&&dialogueOwner.Current is null);'
new='await ClickConfirm(view);Check("actual Accept control frame handled",await route.ProcessNextAsync(stop.Token));await WaitUi(()=>dialogueOwner.Current is null);Check("explicit final control accepts via real client",dialogueOwner.LastOutcome==NewRebindGuideCode.Applied);'
assert old in body;body=body.replace(old,new)
body=body.replace('ACTUAL_CLIENT_TLS_GUIDE1267_1269_CHAIN','ACTUAL_GODOT_DIALOGUE_TLS_1267_1269')
helpers='''
 async Task WaitUi(Func<bool> ready){for(int i=0;i<120;i++){if(ready())return;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}throw new TimeoutException("dialogue_ui_wait");}
 IEnumerable<Node> Desc(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var d in Desc(c))yield return d;}}
 async Task ClickConfirm(NewRebindGuideDialogueView view){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);var button=Desc(view).OfType<Button>().Single(b=>b.Name=="NewRebindDialogueConfirm");if(button.Disabled||!button.IsVisibleInTree())throw new Exception("dialogue_button_disabled");var point=button.GetGlobalRect().GetCenter();if(!GetViewport().GetVisibleRect().HasPoint(point))throw new Exception("dialogue_button_outside");Input.ParseInputEvent(new InputEventMouseMotion{Position=point,GlobalPosition=point});Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
'''
probe='using Godot;using Jianxia2.Client.UI;using Environment=System.Environment;\n'+usings+'\npublic partial class Probe:Node{public override async void _Ready(){try{await Run(OS.GetCmdlineUserArgs());GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}\n'+helpers+'\nasync Task Run(string[] args){\n'+body+'\n}}\n'+tail
(a.stage/'Probe.cs').write_text(probe)
project=E.parse(root/'tests/RebindGuideDialogue/Test.csproj');project.getroot().set('Sdk','Godot.NET.Sdk/4.6.3')
for el in project.findall('.//OutputType'):el.text='Library'
for el in project.findall('.//Compile'):
 value=el.get('Include');el.set('Include','Probe.cs' if value=='Program.cs' else str((root/'tests/RebindGuideDialogue'/value).resolve()))
for el in project.findall('.//ProjectReference'):el.set('Include',str((root/'tests/RebindGuideDialogue'/el.get('Include')).resolve()))
group=E.SubElement(project.getroot(),'ItemGroup')
for file in ['client/UI/Ui.cs','client/UI/SourceFonts.cs','client/UI/SourceIcons.cs','client/UI/NewRebindGuideDialogueView*.cs','client/Business/NewRebindTaskSessionLifetime.cs','client/Business/NewRebindTaskFormAdapter.cs','client/UI/NewSourceTaskFormContract.cs','client/UI/NewQuest1201ConditionAssets.cs','client/UI/SourceUiResourceAssets.cs','client/World/AssetFile.cs','client/UI/SourcePrefabView*.cs','client/UI/SourceUiPngInput.cs','client/UI/SourceScrollRegion.ButtonDrag.cs']:
 E.SubElement(group,'Compile',Include=str(root/file))
project.write(a.stage/'NativeDialogue.csproj',encoding='unicode')
manifest={'generated_probe_sha256':hashlib.sha256(probe.encode()).hexdigest(),'controller_fixture_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'sources':{str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for pattern in ['client/Business/NewRebindGuide*.cs','client/UI/NewRebindGuide*.cs'] for f in root.glob(pattern)}}
(a.stage/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps({'stage':str(a.stage),'status':'GENERATED_ACTUAL_SOURCE_FIXTURE_NO_DEFAULT_REGISTRATION'}))
