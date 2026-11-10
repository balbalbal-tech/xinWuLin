using Godot;
using System.Collections.Immutable;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks,requests;NewConfiguredSourceInventoryView view=null!;
 void Check(bool value,string why){if(!value)throw new Exception(why);GD.Print($"PASS {++checks} {why}");}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready(){try{await Run();GetTree().Quit(0);}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
 async Task Run()
 {
  SourceIdentity.Verify();GetTree().Root.Size=new(1280,720);GetTree().Root.ContentScaleSize=Vector2I.Zero;
  var state=new NewConfiguredInventoryReadClientState();var owner=new NewInventoryClientOwner(new object(),1,1,new("footer-native",1,25,1,1));NewInventoryClientOwner? current=owner;
  var ingress=new NewInventoryClientIngress(owner.Transport,1,1);NewInventoryReadRequest? request=null;
  view=new();AddChild(view);view.Configure(state,()=>current,()=>{request=state.Refresh(current);requests++;},()=>{});
  state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();
  var footer=Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新（只读）");
  Check(footer.IsVisibleInTree()&&!footer.IsQueuedForDeletion(),"capture actual still-live visible footer control");
  var callback=footer.GetSignalConnectionList(Button.SignalName.Pressed).Single()["callable"].AsCallable();
  void Admit(ImmutableArray<NewInventoryReadRow> rows)
  {
   Check(request is not null,"explicit read generated actual protocol request");
   var scope=new NewInventoryReadScope(request!.Owner.CharacterId,request.Owner.ConnectionGeneration,request.Owner.MapId,request.Owner.MapEpoch,request.Owner.WorldRevision,1,new string('a',64),NewConfiguredInventoryRead.InventorySha256(rows));
   var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner,"Page","ok",scope,new(rows.Length,0,1,rows));
   state.Receive(ingress,current,true,NewConfiguredInventoryRead.EncodeReply(reply));view.Render();
   Check(state.Status=="Confirmed"&&state.Display(current) is not null,"synthetic reply admitted through actual protocol state");
  }
  callback.Call();Check(requests==1,"visible footer positive control starts one read");Admit(ImmutableArray<NewInventoryReadRow>.Empty);await Frames();
  view.Hide();Check(!view.Visible&&state.IsOpen&&GodotObject.IsInstanceValid(footer),"programmatic Hide preserves logical open and live footer");
  callback.Call();Check(requests==1,"hidden view callback does not request");Check(view.Visible,"BASELINE observation: finally Render reopens hidden empty bag");await Frames();
  view.Close();callback.Call();Check(!view.Visible&&!state.IsOpen&&requests==1,"logically closed callback neither reopens nor requests");
  state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();callback.Call();Check(requests==2,"visible reopened footer starts second explicit read");Admit(ImmutableArray.Create(new NewInventoryReadRow(NewMobileItemDirectory.Prefix+"1009",1)));await Frames();
  var row=Nodes(view).OfType<Button>().Single(b=>b.Name=="ReadonlyItemDetails0");Check(row.IsVisibleInTree(),"actual1009 detail row exists");
  row.GetSignalConnectionList(Button.SignalName.Pressed).Single()["callable"].AsCallable().Call();await Frames();
  Check(view.DetailOpen&&view.Visible&&!footer.IsVisibleInTree()&&GodotObject.IsInstanceValid(footer),"detail hides source footer while parent remains visible and node alive");
  callback.Call();Check(requests==3&&state.Loading,"BASELINE observation: hidden-source footer callback sends extra readonly request");
  Admit(ImmutableArray.Create(new NewInventoryReadRow(NewMobileItemDirectory.Prefix+"1009",1)));await Frames();
  view.CloseTop();view.Open();await Frames();current=null;callback.Call();
  Check(requests==3&&!view.Visible,"invalid owner callback retires view without request");
  view.QueueFree();await Frames();GD.Print("FOOTER_REFRESH_BASELINE_PASS "+checks);
 }
}
