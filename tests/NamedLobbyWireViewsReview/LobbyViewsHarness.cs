using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
public partial class LobbyViewsHarness:Node
{
 NewSourceCareerCreationView creator=null!;NewSourceRoleSelectionView selector=null!;NewNamedLobbyClientState state=null!;int checks;List<NewCharacterLobbyRequest> sent=[];
 void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);GD.Print("PASS "+(++checks)+" "+name);}
 public override async void _Ready()
 {
  try{
   var layer=new CanvasLayer();AddChild(layer);creator=new();selector=new();layer.AddChild(creator);layer.AddChild(selector);
   var wire=new NewNamedLobbyWireClient((_,r)=>sent.Add(r));state=wire.State;object lease=new();
   string dir=Guid.NewGuid().ToString("N"),session=Guid.NewGuid().ToString("N");var old=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"actual-original","原角色",1,NewNamedCharacterNamePolicy.Id);
   bool Admit(NewCharacterLobbyRequest request,bool accepted,string code,NewCharacterDirectoryListing? list=null,NewCharacterCreationOutcome? creation=null,NewCharacterLobbySelectionResult? selection=null)=>wire.Admit(lease,JsonSerializer.SerializeToUtf8Bytes(new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,request.RequestId,request.Operation,accepted,code,session,list,creation,selection),NewConfiguredWorldContract.Json));
   wire.Authenticate(lease,new string('a',64));Admit(sent.Last(),true,"authenticated",new(dir,2,[old]));Sync();await Frames();
   Check(Source(selector).SourcePath=="Assets/Resources/RoleSelectorForm.prefab","actual selector consumes strictly decoded authenticated listing");
   state.ShowCreator();Sync();await Frames();Input().Text="𐐀新角色";await Click(B(creator,"SourceCareerChoice2"));await Click(B(creator,"SourceCareerCreate"));var create=sent.Last();Sync();await Frames();
   Check(create.Operation==NewCharacterLobbyOperation.ConfirmCreate&&create.Name==Input().Text&&create.Career==2&&SelectedCareer()==2&&!Input().Editable,"real raw input/career2 creates actual shared wire request and retains waiting draft");
   Admit(create,false,"create_rejected");Sync();await Frames();Check(!B(creator,"SourceCareerCreate").Disabled&&state.PendingMutation is null,"exact preConfirm rejection unlocks real original create control");
   Input().Text="𐐀新角色";await Click(B(creator,"SourceCareerChoice2"));await Click(B(creator,"SourceCareerCreate"));create=sent.Last();Sync();await Frames();Admit(create,false,"outcome_unknown");Sync();await Frames();
   Check(!Nodes(creator).OfType<SourcePrefabView>().Any()&&state.PendingMutation is not null,"uncertain server result retires transport and original windows without cancelling create");
   lease=new();wire.Authenticate(lease,new string('a',64));Admit(sent.Last(),true,"authenticated",new(dir,2,[old]));state.ShowCreator();Sync();await Frames();Check(Input().Text==create.Name&&SelectedCareer()==2&&B(creator,"SourceCareerCreate").Disabled,"new authenticated owner preserves exact unknown draft in original input");
   state.ShowSelector();Sync();await Frames();await Click(B(selector,"SourceRoleRow0"));int before=sent.Count;await Click(B(selector,"SourceRoleEnter"));Check(sent.Count==before&&B(selector,"SourceRoleEnter").Disabled,"original selector cannot bypass creator unknown");
   state.RequestOutcome();Admit(sent.Last(),true,"observed",creation:new("NotFound",dir,2,create.OperationId!.Value,null));Sync();await Frames();Check(B(selector,"SourceRoleEnter").Disabled,"decoded NotFound cannot enable original Enter");
   var made=new NewCharacterDirectoryRow(Guid.NewGuid().ToString("N"),"actual-created",create.Name!,2,NewNamedCharacterNamePolicy.Id);state.RequestOutcome();Admit(sent.Last(),true,"observed",creation:new("Committed",dir,4,create.OperationId!.Value,made));Sync();await Frames();Check(state.NeedsListing&&B(selector,"SourceRoleEnter").Disabled&&!wire.EnteredWorld,"committed creation alone is not selected or entered");
   state.RequestList();Admit(sent.Last(),true,"listed",new(dir,4,[old,made]));Sync();await Frames();Check(Text(selector).Contains(made.Name)&&state.Selector.Current!.DirectoryRevision==4,"actual listing restores exact named role and directory revision");
   await Click(B(selector,"SourceRoleRow1"));before=sent.Count;Check(!B(selector,"SourceRoleEnter").Disabled,"actual row admits Enter without selecting server root yet");await Click(B(selector,"SourceRoleEnter"));var select=sent.Last();Sync();await Frames();Check(sent.Count==before+1&&select.SlotId==made.SlotId&&select.Operation==NewCharacterLobbyOperation.Select,"real Enter emits exactly one opaque-slot select packet");
   Admit(select,true,"selected_awaiting_gameplay_join",selection:new(Guid.NewGuid().ToString("N"),dir,4,made));Sync();await Frames();Check(wire.AwaitingGameplay is not null&&!wire.EnteredWorld&&B(selector,"SourceRoleEnter").Disabled&&state.RequestList() is null,"prepared selection stays waiting in original UI pending actual gameplay join");
   var held=B(selector,"SourceRoleEnter");layer.RemoveChild(selector);held.EmitSignal(Godot.Button.SignalName.Pressed);Check(sent.Count==before+1,"exited original selector cannot reuse stale callback");selector.Free();creator.QueueFree();await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_LOBBY_WIRE_VIEWS; actual codec/synthetic transport, not Main/TCP/root");GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 void Sync(){creator.Show(state.Creator);selector.Show(state.Selector);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 static Button B(Node n,string name)=>Nodes(n).OfType<Button>().Single(b=>b.Name==name);
 static SourcePrefabView Source(Node n)=>Nodes(n).OfType<SourcePrefabView>().Single();
 int SelectedCareer()=>Enumerable.Range(1,2).Single(id=>SourcePrefabView.ChildNamed((Control)B(creator,"SourceCareerChoice"+id).GetParent(),"$Select")!.Visible);
 LineEdit Input()=>Nodes(creator).OfType<LineEdit>().Single();
 static string Text(Node n)=>string.Join("\n",Nodes(n).OfType<Label>().Where(x=>x.IsVisibleInTree()).Select(x=>x.Text));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}
