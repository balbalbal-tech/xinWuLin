using Godot;
using Jianxia2.Client.UI;
using System.Collections.Immutable;
public partial class RoleSelectionHarness:Node
{
 sealed class Adapter:INewSourceRoleSelectionAdapter
 {
  public NewRoleSelectionSnapshot? Current{get;set;}
  public bool Valid=true,Allowed=true;public int Selects,Cancels;public string LastId="";
  public HashSet<NewRoleSelectionSnapshot> Settled=new(ReferenceEqualityComparer.Instance);
  public bool IsCurrent(NewRoleSelectionSnapshot s)=>Valid&&ReferenceEquals(Current,s);
  public bool CanSelect(NewRoleSelectionSnapshot s,string id)=>Allowed&&IsCurrent(s)&&s.Rows.Any(r=>r.OpaqueId==id);
  public void RequestSelect(NewRoleSelectionSnapshot s,string id){if(!CanSelect(s,id))throw new Exception("bad select");Selects++;LastId=id;}
  public bool HasDefinitiveOutcome(NewRoleSelectionSnapshot s)=>Settled.Contains(s);
  public void CancelPresentation(NewRoleSelectionSnapshot s)=>Cancels++;
 }
 NewSourceRoleSelectionView view=null!;int checks;
 void Check(bool ok,string msg){if(!ok)throw new Exception("FAIL "+msg);GD.Print("PASS "+(++checks)+" "+msg);}
 NewRoleSelectionSnapshot Snap(object? owner=null,long rev=1,NewRoleSelectionPhase phase=NewRoleSelectionPhase.Ready)=>new(owner??new(),rev,phase,ImmutableArray.Create(new NewRoleSelectionRow("opaque-A","同名侠客",1),new NewRoleSelectionRow("opaque-B","同名侠客",2)),"可信目录测试；不是公共登录");
 public override async void _Ready()
 {
  try{
   var layer=new CanvasLayer();AddChild(layer);view=new();layer.AddChild(view);var a=new Adapter{Current=Snap()};view.Show(a);await Frames();
   Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/RoleSelectorForm.prefab","original RoleSelectorForm retained source");Check(B("SourceRoleEnter").Disabled&&a.Selects==0,"list display never chooses default role or auto enters");Check(!Text().Contains("opaque-A")&&!Text().Contains("opaque-B"),"opaque directory identities never displayed as names/tokens");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440)}){GetTree().Root.Size=size;await Frames();Check(new Rect2(Vector2.Zero,size).Encloses(B("SourceRoleEnter").GetGlobalRect())&&new Rect2(Vector2.Zero,size).Encloses(B("SourceRoleBack").GetGlobalRect()),"original enter/back visible "+size);}
   await Click(B("SourceRoleRow1"));Check(!B("SourceRoleEnter").Disabled&&a.Selects==0,"real row selection is local only");await Click(B("SourceRoleEnter"));Check(a.Selects==1&&a.LastId=="opaque-B","same-name roles select exact opaque ID not name/path or career");B("SourceRoleEnter").EmitSignal(Godot.Button.SignalName.Pressed);Check(a.Selects==1&&B("SourceRoleEnter").Disabled,"duplicate enter blocked");
   var first=a.Current!;await Click(B("SourceRoleBack"));view.Show(a);await Frames();Check(a.Cancels==1&&B("SourceRoleEnter").Disabled,"back/reopen does not resolve pending selection");a.Current=Snap(first.DisplayOwner,2);view.Show(a);await Frames();B("SourceRoleRow0").EmitSignal(Godot.Button.SignalName.Pressed);Check(B("SourceRoleEnter").Disabled&&a.Selects==1,"fresh directory revision cannot unlock old unknown request");a.Settled.Add(first);await Frames();await Click(B("SourceRoleRow0"));Check(!B("SourceRoleEnter").Disabled,"exact old selection result admits a newly chosen role");
   var old=B("SourceRoleEnter");var b=new Adapter{Current=Snap()};view.Show(b);old.EmitSignal(Godot.Button.SignalName.Pressed);await Frames();Check(a.Selects==1&&b.Selects==0,"refresh different owner retires old callbacks");await Click(B("SourceRoleRow0"));b.Allowed=false;await Frames();B("SourceRoleEnter").EmitSignal(Godot.Button.SignalName.Pressed);Check(b.Selects==0&&B("SourceRoleEnter").Disabled,"controller admission denial retained");b.Allowed=true;
   b.Current=Snap(b.Current!.DisplayOwner,2) with{Rows=ImmutableArray.Create(new NewRoleSelectionRow("only-new-id","新名字",1))};view.Show(b);await Frames();Check(B("SourceRoleEnter").Disabled&&!Text().Contains("同名侠客"),"directory refresh discards old selected identity and stale rows");
   var waiting=b.Current with{Phase=NewRoleSelectionPhase.Waiting};b.Current=waiting;view.Show(b);b.Current=Snap(waiting.DisplayOwner,3);view.Show(b);await Frames();B("SourceRoleRow1").EmitSignal(Godot.Button.SignalName.Pressed);Check(B("SourceRoleEnter").Disabled,"waiting snapshot direct replacement retains unknown selection");b.Settled.Add(waiting);await Frames();await Click(B("SourceRoleRow1"));Check(!B("SourceRoleEnter").Disabled,"exact waiting request proof restores explicit selection");
   b.Valid=false;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"directory owner retirement clears UI");b.Valid=true;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"old owner restoration does not resurrect selection");
   var many=new Adapter{Current=Snap() with{Rows=Enumerable.Range(0,6).Select(i=>new NewRoleSelectionRow("directory-"+i,"目录角色"+i,1+i%2)).ToImmutableArray()}};view.Show(many);await Frames();var scroll=Nodes(view).OfType<Control>().Single(n=>n.Name=="SourcePanelClip");var wheelPoint=scroll.GetGlobalRect().GetCenter();for(int i=0;i<8;i++){GetViewport().PushInput(new InputEventMouseButton{Position=wheelPoint,GlobalPosition=wheelPoint,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);GetViewport().PushInput(new InputEventMouseButton{Position=wheelPoint,GlobalPosition=wheelPoint,ButtonIndex=MouseButton.WheelDown,Pressed=false},true);await Frames();}Check(scroll.GetGlobalRect().HasPoint(B("SourceRoleRow5").GetGlobalRect().GetCenter()),"original clipped list scroll reaches last directory row");await Click(B("SourceRoleRow5"));await Click(B("SourceRoleEnter"));Check(many.Selects==1&&many.LastId=="directory-5","actual wheel then original row/enter selects last opaque role");
   var duplicate=new Adapter{Current=Snap() with{Rows=ImmutableArray.Create(new NewRoleSelectionRow("duplicate","甲",1),new NewRoleSelectionRow("duplicate","乙",2))}};bool dup=false;try{view.Show(duplicate);}catch(InvalidDataException e){dup=e.Message=="source_role_directory_snapshot";}Check(dup,"duplicate opaque directory identity rejected before presentation");
   var empty=new Adapter{Current=Snap() with{Rows=ImmutableArray<NewRoleSelectionRow>.Empty}};view.Show(empty);await Frames();Check(B("SourceRoleEnter").Disabled&&Text().Contains("暂无角色"),"empty trusted directory does not invent a fresh role");
   var path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacySupportedRoleSelector.json");var bytes=System.IO.File.ReadAllBytes(path);view.Clear();try{System.IO.File.Delete(path);var invalid=new Adapter{Current=Snap() with{Rows=ImmutableArray.Create(new NewRoleSelectionRow("a","bad",3))}};bool model=false;try{view.Show(invalid);}catch(InvalidDataException e){model=e.Message=="source_role_directory_snapshot";}Check(model,"unsupported career rejected before missing resource");bool local=false;try{view.Show(b);}catch(NewSourceRoleSelectionResourceException){local=true;}Check(local&&!Nodes(view).OfType<SourcePrefabView>().Any(),"local resource failure leaves no panel");}finally{System.IO.File.WriteAllBytes(path,bytes);}
   view.Show(b);await Frames();await Click(B("SourceRoleRow0"));Check(!B("SourceRoleEnter").Disabled,"original selector recovers after local resource restoration");var exit=B("SourceRoleEnter");layer.RemoveChild(view);exit.EmitSignal(Godot.Button.SignalName.Pressed);Check(b.Selects==0,"exit retires selection callback");view.Free();await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_ROLE_SELECTOR_COMPONENT_ONLY; no root selection or public login");GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 Button B(string name)=>Nodes(view).OfType<Button>().Single(b=>b.Name==name);
 string Text()=>string.Join("\n",Nodes(view).OfType<Label>().Where(l=>l.IsVisibleInTree()).Select(l=>l.Text));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}
