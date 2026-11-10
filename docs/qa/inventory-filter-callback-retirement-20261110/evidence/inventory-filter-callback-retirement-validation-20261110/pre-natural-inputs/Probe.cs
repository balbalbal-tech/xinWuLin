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
  var order=(OptionButton)view.FindChild("ReadonlyInventoryOrder",true,false);
  var category=(OptionButton)view.FindChild("ReadonlyInventoryCategory",true,false);
  var textCallback=query.GetSignalConnectionList(LineEdit.SignalName.TextChanged).Single()["callable"].AsCallable();
  var orderCallback=order.GetSignalConnectionList(OptionButton.SignalName.ItemSelected).Single()["callable"].AsCallable();
  var categoryCallback=category.GetSignalConnectionList(OptionButton.SignalName.ItemSelected).Single()["callable"].AsCallable();
  Check(GodotObject.IsInstanceValid(query)&&GodotObject.IsInstanceValid(order)&&GodotObject.IsInstanceValid(category),"capture real callbacks while controls live");
  view.Hide();await Frames();Check(!view.Visible&&state.IsOpen,"source inventory hidden but logical same owner open");
  textCallback.Call("1009");await Frames();Check(view.Visible&&Rows().Contains("opaque1009")&&!Rows().Contains("锡杖"),"BASELINE observed old hidden query callback reopens and filters inventory");
  view.Hide();await Frames();orderCallback.Call(1L);await Frames();Check(view.Visible,"BASELINE observed old hidden sort callback reopens inventory");
  view.Hide();await Frames();categoryCallback.Call(1L);await Frames();Check(view.Visible&&Rows().Contains("opaque1009")&&!Rows().Contains("水火棍"),"BASELINE observed old hidden category callback reopens and filters inventory");
  Check(requests==1,"baseline callbacks do not send read or item operations");
  view.QueueFree();await Frames();GD.Print("FILTER_CALLBACK_BASELINE_PASS "+checks);
 }
}
