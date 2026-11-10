using Godot;
using System.Collections.Immutable;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks,requests;NewConfiguredSourceInventoryView view=null!;LineEdit query=null!;
 void Check(bool value,string why){if(!value)throw new Exception(why);GD.Print($"PASS {++checks} {why}");}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Key(Key code,bool pressed,uint unicode=0)=>GetViewport().PushInput(new InputEventKey{Keycode=code,PhysicalKeycode=code,Unicode=unicode,Pressed=pressed},true);
 async Task Enter(){query.GrabFocus();query.Edit();Key(Godot.Key.Enter,true);Key(Godot.Key.Enter,false);await Frames();}
 async Task TypeAscii(string text){query.GrabFocus();query.Edit();query.SelectAll();Key(Godot.Key.Backspace,true);Key(Godot.Key.Backspace,false);foreach(char c in text){Key(Godot.Key.None,true,c);Key(Godot.Key.None,false,c);}await Frames();Check(query.Text==text,"real keyboard text "+text);}
 async Task SignalText(string text){query.Text=text;query.EmitSignal(LineEdit.SignalName.TextChanged,text);await Frames();}
 string Rows()=>((Control)view.FindChild("ConfirmedInventoryRows",true,false)).GetChildren().OfType<Label>().Single().Text;
 Callable Capture()=>query.GetSignalConnectionList(LineEdit.SignalName.TextSubmitted).Single()["callable"].AsCallable();
 public override async void _Ready(){try{await Run();GetTree().Quit(0);}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
 async Task Run()
 {
  SourceIdentity.Verify();
  GetTree().Root.Size=new(1280,720);GetTree().Root.ContentScaleSize=Vector2I.Zero;
  var state=new NewConfiguredInventoryReadClientState();var owner=new NewInventoryClientOwner(new object(),1,1,new("query-native",1,25,1,1));NewInventoryClientOwner? current=owner;
  var ingress=new NewInventoryClientIngress(owner.Transport,1,1);NewInventoryReadRequest? request=null;
  view=new();AddChild(view);view.Configure(state,()=>current,()=>{request=state.Refresh(current);requests++;},()=>{});
  state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();
  Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新（只读）").EmitSignal(Button.SignalName.Pressed);
  Check(requests==1&&request is not null,"one explicit initial read");
  var entries=new[]{new NewInventoryReadRow(NewMobileItemDirectory.Prefix+"1009",1),new NewInventoryReadRow(NewMobileItemDirectory.Prefix+"1010",2),new NewInventoryReadRow("opaque1009",3)}.ToImmutableArray();
  var scope=new NewInventoryReadScope(request!.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,request.Owner.WorldRevision,1,new string('a',64),NewConfiguredInventoryRead.InventorySha256(entries));
  var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",scope,new(3,0,1,entries));
  state.Receive(ingress,current,true,NewConfiguredInventoryRead.EncodeReply(reply));view.Render();await Frames();var snapshot=state.Display(current);
  Check(state.Status=="Confirmed"&&snapshot is not null,"actual protocol state admitted synthetic confirmed inventory");
  query=(LineEdit)view.FindChild("ReadonlyInventorySearch",true,false);
  await TypeAscii("#1009");Check(Rows().Contains("水火棍")&&!Rows().Contains("锡杖")&&!Rows().Contains("opaque1009"),"exact row projection excludes opaque collision");
  var old=Capture();await Enter();Check(view.DetailOpen,"explicit real Enter opens exact sole result");view.CloseTop();await Frames();Check(!view.DetailOpen,"explicit close returns bag");
  foreach(var q in new[]{"id:1010","#0","#4294967296","#"}){await TypeAscii(q);await Enter();if(q=="id:1010"){Check(view.DetailOpen,"ASCII id exact Enter");view.CloseTop();await Frames();}else Check(!view.DetailOpen&&!Rows().Contains("水火棍")&&!Rows().Contains("锡杖"),"invalid reserved input cannot open detail "+q);}
  foreach(var q in new[]{"物品:1009","物品：1009"}){await SignalText(q);Check(Rows().Contains("水火棍")&&!Rows().Contains("opaque1009"),"Chinese prefix signal-level exact projection "+q);}
  old.Call("#1009");await Frames();Check(!view.DetailOpen,"old submit delegate after query replacement retired");
  await TypeAscii("1009");Check(Rows().Contains("水火棍")&&Rows().Contains("opaque1009"),"bare number retains substring behavior");await Enter();Check(!view.DetailOpen,"ambiguous ordinary query never guesses detail");
  await TypeAscii("#1009");var hidden=Capture();view.Hide();hidden.Call("#1009");await Frames();Check(!view.Visible&&!view.DetailOpen,"hidden old exact callback does not reopen");
  view.Open();await Frames();await TypeAscii("#1009");var retired=Capture();current=owner with{Transport=new object()};await Frames();retired.Call("#1009");await Frames();Check(!view.Visible&&!view.DetailOpen,"new owner retires exact callback");
  Check(requests==1,"query/Enter/close/retirement never request inventory or item actions");Check(snapshot!.Entries.SequenceEqual(entries),"captured confirmed snapshot rows unchanged");
  view.QueueFree();await Frames();GD.Print("EXACT_QUERY_NATIVE_PASS "+checks);
 }
}
