using Godot;
using System.Collections.Immutable;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks,requests,readonlyRefreshes,equipmentOperations;string readBlock="";NewConfiguredSourceInventoryView view=null!;LineEdit query=null!;
 void Check(bool value,string why){if(!value)throw new Exception(why);GD.Print($"PASS {++checks} {why}");}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Key(Key code,bool pressed,uint unicode=0)=>GetViewport().PushInput(new InputEventKey{Keycode=code,PhysicalKeycode=code,Unicode=unicode,Pressed=pressed},true);
 async Task Enter(){query.GrabFocus();query.Edit();Key(Godot.Key.Enter,true);Key(Godot.Key.Enter,false);await Frames();}
 async Task TypeAscii(string text){query.GrabFocus();query.Edit();query.SelectAll();Key(Godot.Key.Backspace,true);Key(Godot.Key.Backspace,false);foreach(char c in text){Key(Godot.Key.None,true,c);Key(Godot.Key.None,false,c);}await Frames();Check(query.Text==text,"real keyboard text "+text);}
 async Task SignalText(string text){query.Text=text;query.EmitSignal(LineEdit.SignalName.TextChanged,text);await Frames();}
 async Task Click(Control b)
 {
  var box=b.GetGlobalTransform()*new Rect2(Vector2.Zero,b.Size);Check(b.IsVisibleInTree()&&GetViewport().GetVisibleRect().Grow(.5f).Encloses(box),"readonly refresh pointer target visible and on screen");var at=box.GetCenter();
  GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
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
  view.ConfigureTraining(()=>true,()=>null,()=>equipmentOperations++,()=>false);
  view.ConfigureTrainingAcquisitionGuide(()=>"组合界面来源提示；不是当前领取资格");
  view.ConfigureTrainingReadRefresh(()=>readBlock,()=>readonlyRefreshes++);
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
  Callable TextCall()=>query.GetSignalConnectionList(LineEdit.SignalName.TextChanged).Single()["callable"].AsCallable();
  Callable OrderCall()=>order.GetSignalConnectionList(OptionButton.SignalName.ItemSelected).Single()["callable"].AsCallable();
  Callable CategoryCall()=>category.GetSignalConnectionList(OptionButton.SignalName.ItemSelected).Single()["callable"].AsCallable();
  var oldText=TextCall();var oldOrder=OrderCall();var oldCategory=CategoryCall();
  query.GrabFocus();query.Edit();query.SelectAll();Key(Godot.Key.Backspace,true);Key(Godot.Key.Backspace,false);
  foreach(char c in "1009"){Key(Godot.Key.None,true,c);Key(Godot.Key.None,false,c);}
  Check(query.Text=="1009","actual keyboard updates text before same-frame Hide");
  view.Hide();await Frames();Check(!view.Visible&&state.IsOpen,"natural deferred text does not reopen hidden bag");
  oldText.Call("1009");oldOrder.Call(1L);oldCategory.Call(1L);await Frames();Check(!view.Visible,"all captured hidden callbacks remain inert");
  view.Open();await Frames();Check(view.Visible&&Rows().Contains("水火棍")&&Rows().Contains("锡杖")&&Rows().Contains("opaque1009"),"reopen resets projection and installs live bindings");
  string before=Rows();query.Text="1009";order.Select(1);category.Select(1);
  oldText.Call("1009");oldOrder.Call(1L);oldCategory.Call(1L);
  Check(Rows()==before,"old generation cannot affect reopened controls even matching actual control values");
  query.Text="";order.Select(0);category.Select(0);
  await TypeAscii("1010");Check(Rows().Contains("锡杖")&&!Rows().Contains("水火棍"),"reopened current keyboard query still works");
  await TypeAscii("");category.Select(1);category.EmitSignal(OptionButton.SignalName.ItemSelected,1L);await Frames();Check(Rows().Contains("opaque1009")&&!Rows().Contains("水火棍"),"current category selection signal works");
  category.Select(0);category.EmitSignal(OptionButton.SignalName.ItemSelected,0L);await Frames();order.Select(1);order.EmitSignal(OptionButton.SignalName.ItemSelected,1L);await Frames();Check(Rows().IndexOf("opaque1009",StringComparison.Ordinal)<Rows().IndexOf("水火棍",StringComparison.Ordinal),"current quantity sort signal works");
  var precedingOwnerText=TextCall();var precedingOwnerOrder=OrderCall();var precedingOwnerCategory=CategoryCall();
  var nextOwner=owner with{Transport=new object(),LocalGeneration=2,ReceiveGeneration=2,Source=owner.Source with{ConnectionGeneration=2}};current=nextOwner;state.Activate(nextOwner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();
  Nodes(view).OfType<Button>().Single(x=>x.Text=="刷新（只读）").EmitSignal(Button.SignalName.Pressed);
  Check(requests==2&&request!.Owner.ConnectionGeneration==2,"explicit new owner read is separate");
  var nextScope=new NewInventoryReadScope(request!.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,request.Owner.WorldRevision,1,new string('b',64),NewConfiguredInventoryRead.InventorySha256(entries));
  var nextReply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",nextScope,new(3,0,1,entries));
  state.Receive(new(nextOwner.Transport,2,2),current,true,NewConfiguredInventoryRead.EncodeReply(nextReply));view.Render();await Frames();Check(state.Status=="Confirmed"&&view.Visible,"new owner independently admitted and visible");
  before=Rows();query.Text="1009";order.Select(1);category.Select(1);precedingOwnerText.Call("1009");precedingOwnerOrder.Call(1L);precedingOwnerCategory.Call(1L);Check(Rows()==before,"previous owner callbacks cannot alter new-owner projection despite matching current controls");
  query.Text="";order.Select(0);category.Select(0);await TypeAscii("1010");Check(Rows().Contains("锡杖")&&!Rows().Contains("水火棍"),"new owner legitimate keyboard input not permanently disabled");
  var currentText=TextCall();currentText.Call("1009");Check(Rows().Contains("锡杖")&&!Rows().Contains("水火棍"),"mismatched delayed text does not replace actual text");
  await TypeAscii(NewMobileItemDirectory.Prefix+"1009");var beforeDetail=TextCall();await Enter();Check(view.DetailOpen,"normal unique query opens real detail");beforeDetail.Call(query.Text);await Frames();Check(view.DetailOpen,"source-hidden callback cannot dismiss existing detail");view.CloseTop();await TypeAscii("1010");Check(Rows().Contains("锡杖")&&!Rows().Contains("水火棍"),"same-frame keyboard immediately after detail close updates projection without awaiting rebind");
  Check(requests==2,"filter lifecycle only two explicit reads and no item operations");
  Check(Nodes(view).OfType<Label>().Any(x=>x.Text.Contains("组合界面来源提示；不是当前领取资格")),"source-guide delegate text retained in composed view; fixture text not source eligibility proof");
  await TypeAscii("#1009");Check(Rows().Contains("水火棍")&&!Rows().Contains("opaque1009"),"exact-ID query coexists with owner-bound input handlers");await Enter();Check(view.DetailOpen,"composed exact-ID explicit Enter opens detail");
  var description=Nodes(view).OfType<Label>().Single(x=>x.Text.Contains("原版槽位：武器"));
  Check(description.Text.Contains("不代表当前可装备")&&description.Text.Contains("原版要求资料：等级字段1")&&description.Text.Contains("不判断当前使用或装备资格"),"slot and original requirement notes survive composition");
  var action=Nodes(view).OfType<Button>().Single(x=>x.Name=="ReadonlyItemTrainingEquipment");var refreshOld=action.GetSignalConnectionList(Button.SignalName.Pressed).Single()["callable"].AsCallable();
  Check(!action.Disabled&&description.Text.Contains("跨请求不保证同一存档根"),"readonly refresh entry retains sequential non-atomic warning");
  readBlock="组合只读入口暂不可用";view.Render();await Frames();Check(action.Disabled&&description.Text.Contains(readBlock),"current readonly block remains visible");
  refreshOld.Call();await Frames();Check(readonlyRefreshes==0&&equipmentOperations==0&&view.DetailOpen,"blocked captured refresh callback neither requests nor mutates");
  readBlock="";view.Render();await Frames();await Click(action);Check(readonlyRefreshes==1&&equipmentOperations==0&&!view.DetailOpen,"real pointer invokes one readonly delegate and closes detail; not real Main request");
  refreshOld.Call();await Frames();Check(readonlyRefreshes==1&&!view.DetailOpen,"old refresh callback cannot replay after detail generation retired");
  Check(query.Text=="#1009"&&Rows().Contains("水火棍")&&!Rows().Contains("opaque1009"),"explicit readonly return preserves exact query and projection");
  await TypeAscii("id:1010");await Enter();Check(view.DetailOpen,"second verified prototype exact query remains usable");
  Check(Nodes(view).OfType<Label>().Any(x=>x.Text.Contains("原版槽位：武器")&&x.Text.Contains("原版要求资料：等级字段1")),"second verified prototype original notes retained");
  Check(!Nodes(view).OfType<Button>().Any(x=>x.Name=="ReadonlyItemTrainingEquipment"),"other prototype does not gain training equipment action");
  Check(requests==2&&readonlyRefreshes==1&&equipmentOperations==0,"only two explicit synthetic inventory reads and one readonly delegate; zero equipment operations");
  view.QueueFree();await Frames();GD.Print("READONLY_COMPOSITION_NATIVE_PASS "+checks);
 }
}
