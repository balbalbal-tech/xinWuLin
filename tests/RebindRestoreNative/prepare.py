import pathlib,shutil,json,hashlib,argparse,xml.etree.ElementTree as E
p=argparse.ArgumentParser();p.add_argument('stage',type=pathlib.Path);a=p.parse_args();root=pathlib.Path(__file__).resolve().parents[2];here=pathlib.Path(__file__).resolve().parent
if a.stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(a.stage.parent).free<2*1024**3+256*1024**2:raise ValueError('disk_reserve')
a.stage.mkdir()
shutil.copytree(root/'client/assets/fonts',a.stage/'assets/fonts',ignore=shutil.ignore_patterns('*.import'))
for name in ['project.godot','Probe.tscn']:shutil.copyfile(here/name,a.stage/name)
for name in ['user-data','user-config','user-cache']:(a.stage/name).mkdir();(a.stage/name/'.gdignore').touch()
source=root/'tests/RebindGuideRestoreClient/Program.cs';s=source.read_text();i=s.index('string repo=');j=s.index('sealed class Clock:');usings=s[:i];body=s[i:j];tail=s[j:]
old='var reply=await Exchange(()=>selected.RestoreBoundAsync(selected.Current.RequestId,stop.Token));'
new='''using var lifetime=new NewRebindTaskSessionLifetime(selected);
var restoreView=new NewRebindTaskRestoreView();AddChild(restoreView);
long beforeUi=selected.Current.RequestId;var cancelledIntent=lifetime.PrepareRestore();restoreView.Bind(lifetime,cancelledIntent);
await Click(restoreView,"NewRebindRestoreCancel");
Check("actual Cancel control does not send a recovery frame",selected.Current.RequestId==beforeUi&&store.ReadCommittedBytes().SequenceEqual(bytes)&&!lifetime.IsCurrent(cancelledIntent));
restoreView.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
Check("destroying dismissed recovery panel preserves client",selected.Current.RequestId==beforeUi);
restoreView=new NewRebindTaskRestoreView();AddChild(restoreView);
var staleIntent=lifetime.PrepareRestore();restoreView.Bind(lifetime,staleIntent);
await Exchange(()=>selected.CancelAsync(stop.Token));await WaitUi(()=>Desc(restoreView).OfType<Button>().Single(b=>b.Name=="NewRebindRestoreConfirm").Disabled);
Check("external reply disables obsolete recovery control",Desc(restoreView).OfType<Button>().Single(b=>b.Name=="NewRebindRestoreConfirm").Disabled);
Check("forged intent cannot execute",!await lifetime.RestoreAsync(staleIntent with{},stop.Token));
restoreView.Dismiss();var intended=lifetime.PrepareRestore();restoreView.Bind(lifetime,intended);
await Click(restoreView,"NewRebindRestoreConfirm");
Check("actual pending button disables repeat",Desc(restoreView).OfType<Button>().Single(b=>b.Name=="NewRebindRestoreConfirm").Disabled&&!await lifetime.RestoreAsync(intended,stop.Token));
Check("actual UI recovery frame processes",await route.ProcessNextAsync(stop.Token));
await WaitUi(()=>lifetime.LastRestoreOutcome==NewRebindGuideCode.Restored);
var reply=selected.Current;
Check("recovery UI reports binding without reward claim",Desc(restoreView).OfType<Label>().Single(l=>l.Name=="NewRebindRestoreStatus").Text.Contains("尚未提交任务或发放奖励"));
restoreView.Dismiss();restoreView.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
Check("normal recovered panel dismissal keeps unique client",selected.Current.Code==NewRebindGuideCode.Restored);
'''
assert old in body;body=body.replace(old,new).replace('ACTUAL_CLIENT_TLS_EXPLICIT_RESTORE','ACTUAL_GODOT_RECOVERY_TLS')
helpers='''
 async Task WaitUi(Func<bool> ready){for(int i=0;i<120;i++){if(ready()){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);return;}await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}throw new TimeoutException("restore_ui_wait");}
 IEnumerable<Node> Desc(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var d in Desc(c))yield return d;}}
 async Task Click(Control view,string name){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);var button=Desc(view).OfType<Button>().Single(b=>b.Name==name);if(button.Disabled||!button.IsVisibleInTree())throw new Exception("restore_button_disabled");var point=button.GetGlobalRect().GetCenter();if(!GetViewport().GetVisibleRect().HasPoint(point))throw new Exception("restore_button_outside:"+button.GetGlobalRect()+":"+GetViewport().GetVisibleRect());Input.ParseInputEvent(new InputEventMouseMotion{Position=point,GlobalPosition=point});Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
'''
probe='using Godot;using Jianxia2.Client.UI;using Environment=System.Environment;\n'+usings+'\npublic partial class Probe:Node{public override async void _Ready(){try{await Run(OS.GetCmdlineUserArgs());GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}\n'+helpers+'\nasync Task Run(string[] args){GetTree().Root.ContentScaleSize=new(1280,720);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.Size=new(1280,720);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);\n'+body+'\n}}\n'+tail
(a.stage/'Probe.cs').write_text(probe)
project=E.parse(root/'tests/RebindGuideRestoreClient/Test.csproj');project.getroot().set('Sdk','Godot.NET.Sdk/4.6.3')
for el in project.findall('.//OutputType'):el.text='Library'
for el in project.findall('.//Compile'):
 value=el.get('Include');el.set('Include','Probe.cs' if value=='Program.cs' else str((root/'tests/RebindGuideRestoreClient'/value).resolve()))
for el in project.findall('.//ProjectReference'):el.set('Include',str((root/'tests/RebindGuideRestoreClient'/el.get('Include')).resolve()))
group=E.SubElement(project.getroot(),'ItemGroup')
patterns=['client/UI/Ui.cs','client/UI/SourceFonts.cs','client/UI/SourceIcons.cs','client/World/AssetFile.cs','client/UI/NewRebindTaskRestoreView.cs','client/Business/NewRebindTaskSessionLifetime*.cs','client/Business/NewRebindGuideDialogueController.cs','client/Business/NewRebindTaskFormAdapter.cs','client/UI/NewSourceTaskFormContract.cs']
for pattern in patterns:E.SubElement(group,'Compile',Include=str(root/pattern))
project.write(a.stage/'NativeDialogue.csproj',encoding='unicode')
manifest={'generated_probe_sha256':hashlib.sha256(probe.encode()).hexdigest(),'fixture_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'sources':{str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for pattern in patterns for f in root.glob(pattern)}}
(a.stage/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps({'stage':str(a.stage),'status':'GENERATED_ACTUAL_SOURCE_FIXTURE_NO_DEFAULT_REGISTRATION'}))
