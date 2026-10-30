using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using System.Reflection;
public partial class CharacterReadHarness:Node
{
 private int checks,opens,reconnects,maps,upgrades,bags;
 private NewConfiguredSourceCharacterView view=null!;
 private NewConfiguredSourceHudView hud=null!;
 private readonly NewCharacterReadOwner owner=new(new object(),1,1,"confirmed-character",10,1,2);
 private NewConfiguredCharacterReadSnapshot Sample=>new(owner,2,75,30,45,90,100);
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new Vector2I(1920,1080);
   var canvas=new CanvasLayer();AddChild(canvas);
   var reconnect=new Button{Text="重新连接",Position=new(1480,20),Size=new(180,50)};canvas.AddChild(reconnect);reconnect.Pressed+=()=>{reconnects++;view?.Close();};
   hud=new();canvas.AddChild(hud);view=new();canvas.AddChild(view);
   hud.Configure(()=>maps++,()=>upgrades++,()=>bags++,()=>{opens++;view.Open(Sample);hud.Hide();});
   hud.Present(true,null,null,true,false,false,false);await Frames();
   var entry=Find<Button>(hud,"SourceHudCharacter")??throw new Exception("missing original character entry");
   Check(entry.Disabled,"original AttributeBtn entry exists but waits for confirmed ledger");
   Check(!view.IsOpen&&view.GetChildCount()==0,"no character form or sample values before explicit open");
   await Click(reconnect);Check(reconnects==1,"positive control header click before open");
   hud.Present(true,null,null,true,false,false,true);
   await Click(Find<Button>(hud,"SourceHudMenu")!);Check(entry.IsVisibleInTree(),"original expanded HUD menu exposes character entry");
   await Click(entry);Check(opens==1&&view.IsOpen,"real original AttributeBtn pointer opens retained character form");
   await Click(entry);Check(opens==1,"repeated hidden HUD entry click cannot open a second panel");
   var form=Find<SourcePrefabView>(view,"UnityLegacyRoleBagForm")!;
   var panel=form.Object("$RoleAttributeForm?")!;
   Check(form.SourcePath=="Assets/Resources/RoleBagForm.prefab"&&panel.IsVisibleInTree(),"original Unity character subtree is active");
   Check(!form.Object("$MainBagForm?")!.IsVisibleInTree()&&!form.Object("$SubBagForm?")!.IsVisibleInTree(),"character entry does not expose inventory panes");
   foreach(string unknown in new[]{"EquipGridPanel","$RoleModel","$ma","$ManuallevelupBtn","charm","fighting","wuxing","needexp","presentexp"})
    Check(!SourcePrefabView.ChildNamed(panel,unknown)!.IsVisibleInTree(),"no unconfirmed sample subtree: "+unknown);
   string text=Values();Check(text.Contains("等级：2")&&text.Contains("累计获得经验：75")&&text.Contains("已花费经验：30")&&text.Contains("可用经验：45")&&text.Contains("生命：90 / 100"),"only explicit confirmed ledger and health values displayed");
   Check(!text.Contains("姓名")&&!text.Contains("MP")&&!text.Contains("攻击")&&!text.Contains("新侠客"),"no fabricated name MP or combat attributes");
   Check(form.Buttons().Where(x=>x.Button.IsVisibleInTree()&&!x.Button.Disabled).Select(x=>x.Button.Name.ToString()).SequenceEqual(new[]{"SourceCharacterClose"}),"original close is the only enabled character action");
   Check(new Rect2(Vector2.Zero,GetViewport().GetVisibleRect().Size).Encloses(Find<Label>(view,"ConfirmedCharacterValues")!.GetGlobalRect()),"read-only value area stays within explicit 1920x1080 viewport");
   view.Present(Sample with{Hp=80});Check(Values().Contains("生命：80 / 100")&&opens==1,"same-owner confirmed health refresh does not reopen or request an action");
   view.Present(Sample with{Hp=null,MaxHp=null});Check(!Values().Contains("生命："),"unknown health row hidden rather than filled with sample HP");
   view.Present(Sample);await Click(Find<Button>(view,"SourceCharacterClose")!);Check(!view.IsOpen&&Values()=="","original close clears visible values and owner");
   view.Present(Sample);Check(!view.IsOpen&&Values()=="","late same-owner presentation cannot reopen closed panel");
   view.Open(Sample);await Click(reconnect);Check(reconnects==2&&!view.IsOpen,"explicit reconnect remains pointer-reachable with visible character panel");
   view.Open(Sample);view._Notification((int)NotificationApplicationFocusOut);Check(!view.IsOpen,"focus loss retires character view");
   foreach(var changed in new[]{owner with{Transport=new object()},owner with{LocalGeneration=2},owner with{ReceiveGeneration=2},owner with{CharacterId="other"},owner with{ServerGeneration=11},owner with{MapId=3},owner with{MapEpoch=3}})
   {view.Open(Sample);view.Present(Sample with{Owner=changed});Check(!view.IsOpen,"changed transport/owner/scope cannot retain old character values");}
   view.Open(Sample);view.Present(null);Check(!view.IsOpen,"unavailable disconnected/dead/travel snapshot clears form");
   foreach(var invalid in new[]{Sample with{Level=0},Sample with{Available=44},Sample with{Spent=76},Sample with{Hp=-1},Sample with{Hp=101},Sample with{MaxHp=null},Sample with{Owner=owner with{ReceiveGeneration=0}}})
    Check(!view.Open(invalid)&&!view.IsOpen,"invalid read-only snapshot never installs sample panel");
   var main=new CharacterInputHost();AddChild(main);Set(main,"characterView",view);
   view.Open(Sample);
   Check((bool)Property(main,"BasicAttackModalOpen")&&(bool)Property(main,"NpcApproachModalOpen"),"actual Main attack and NPC approach modal gates include character view");
   Check(!(bool)Call(main,"ManualOpenAllowed")&&!(bool)Call(main,"GuideInteractionAllowed"),"actual Main manual/guide gates refuse character foreground");
   foreach(var key in new[]{Key.M,Key.Key1,Key.Space}){main._UnhandledInput(new InputEventKey{Pressed=true,Keycode=key});Check(view.IsOpen,"actual Main consumes world shortcut while character open: "+key);}
   main._UnhandledInput(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=new(1000,900)});Check(view.IsOpen,"actual Main consumes world/NPC pointer while character open");
   main._UnhandledInput(new InputEventKey{Pressed=true,Keycode=Key.Escape});Check(!view.IsOpen,"actual Main Escape closes character before other world handling");
   Check(maps==0&&upgrades==0&&bags==0,"character interaction never invokes map upgrade or bag actions");
   GD.Print($"PASS {checks} original read-only character engine checks; actual product UI and Main early gates, synthetic admitted snapshots, no live TCP/GPU claim.");GetTree().Quit(0);
  }
  catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
 private static void Set(object target,string name,object value)=>typeof(NewConfiguredWorldMain).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(target,value);
 private static object Property(object target,string name)=>typeof(NewConfiguredWorldMain).GetProperty(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(target)!;
 private static object Call(object target,string name)=>typeof(NewConfiguredWorldMain).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(target,null)!;
 private string Values()=>Find<Label>(view,"ConfirmedCharacterValues")?.Text??"";
 private static T? Find<T>(Node root,string name)where T:Node=>Nodes(root).OfType<T>().FirstOrDefault(n=>n.Name==name);
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var item in Nodes(child))yield return item;}
 private async Task Frames(int count=2){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private async Task Click(Button button)
 {
  var p=button.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=p,GlobalPosition=p},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=p,GlobalPosition=p},true);await Frames();
 }
 private void Check(bool value,string name){checks++;if(!value)throw new Exception("FAIL "+name);GD.Print("PASS "+name);}
}
