using Godot;
using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
public partial class Probe:Node
{
 int checks,requests,actions;
 void Check(bool ok,string why){if(!ok)throw new Exception(why);GD.Print($"PASS {++checks} {why}");}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 Rect2 Bounds(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 async Task Click(Control b){var box=Bounds(b);if(!b.IsVisibleInTree()||!GetViewport().GetVisibleRect().Grow(.5f).Encloses(box))throw new Exception("pointer target outside viewport");var at=box.GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 static NewInventoryReadReply Page(NewInventoryReadRequest q,ImmutableArray<NewInventoryReadRow> rows,long revision){string inv=NewConfiguredInventoryRead.InventorySha256(rows);string root=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(q.Owner.CharacterId+":"+revision+":"+inv))).ToLowerInvariant();return new(1,NewConfiguredInventoryRead.Mode,q.RequestId,q.Owner,"Page","ok",new(q.Owner.CharacterId,q.Owner.ConnectionGeneration,q.Owner.MapId,q.Owner.MapEpoch,q.Owner.WorldRevision,revision,root,inv),new(rows.Length,0,1,rows));}
 public override async void _Ready(){try{
 GetTree().Root.Size=new(960,540);GetTree().Root.ContentScaleSize=Vector2I.Zero;
 var owner=new NewInventoryClientOwner(new object(),1,1,new("metadata-owner",1,25,1,1));var current=owner;var state=new NewConfiguredInventoryReadClientState();state.Activate(owner,NewConfiguredInventoryRead.Mode);NewInventoryReadRequest? request=null;
 var view=new NewConfiguredSourceInventoryView();AddChild(view);view.Configure(state,()=>current,()=>{request=state.Refresh(current);requests++;},()=>{});view.ConfigureTraining(()=>false,()=>null,()=>actions++);view.Open();await Frames();
 var refresh=Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新（只读）");await Click(refresh);
 Check(state.Loading&&requests==1&&!view.DetailOpen,"loading has no fabricated detail");
 var entries=NewMobileItemDirectory.Entries.Keys.Select(id=>new NewInventoryReadRow(NewMobileItemDirectory.Prefix+id,1)).Append(new NewInventoryReadRow("opaque-metadata-item",1)).OrderBy(x=>x.RawKey,StringComparer.Ordinal).ToImmutableArray();
 void Receive(NewInventoryReadReply reply){state.Receive(new(current.Transport,current.LocalGeneration,current.ReceiveGeneration),current,true,NewConfiguredInventoryRead.EncodeReply(reply));view.Render();}
 Receive(Page(request!,entries,1));await Frames();Check(state.Status=="Confirmed"&&GetViewport().GetVisibleRect().Size.IsEqualApprox(new Vector2(960,540)),"real State confirmed at960x540");
 var query=(LineEdit)view.FindChild("ReadonlyInventorySearch",true,false);
 async Task<Button> Select(string q){query.Text=q;query.EmitSignal(LineEdit.SignalName.TextChanged,q);await Frames();var b=Nodes(view).OfType<Button>().Single(x=>x.Name=="ReadonlyItemDetails0");await Click(b);return b;}
 Label Description(){var tip=Nodes(view).OfType<SourcePrefabView>().Single(x=>x.SourcePath=="Assets/Resources/ItemTips.prefab");return Nodes(tip).Single(x=>x.Name=="ReadonlyItemDetailText").GetChildren().OfType<Label>().Single();}
 foreach(uint id in NewMobileItemDirectory.Entries.Keys.Order()){
  string key=NewMobileItemDirectory.Prefix+id;await Select(id.ToString());var text=Description();
  Check(view.DetailOpen&&text.Text.Contains(NewInventoryOriginalSlotProjection.Describe(key)),id+" actual original slot");
  Check(text.Text.Contains(NewInventoryOriginalRequirementsProjection.Describe(key)),id+" actual source requirement");
  Check(text.AutowrapMode==TextServer.AutowrapMode.WordSmart&&text.Text.Contains("不判断当前使用或装备资格"),id+" wrapped plain metadata not authority");
  var scroll=Nodes(view).OfType<SourceScrollRegion>().Single(x=>x.Name=="ReadonlyItemDetailScroll");scroll.RefreshBounds();Check(GetViewport().GetVisibleRect().Grow(.5f).Encloses(Bounds(scroll)),id+" actual detail scroll within960");
  if(id is 1005 or 1004 or 1014 or 34901 or 34925){var at=Bounds(scroll).GetCenter();for(int i=0;i<24&&!scroll.AtBottom;i++){GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);await Frames();}Check(scroll.AtBottom,id+" physical wheel reaches trailing text");}
  view.CloseTop();await Frames();Check(!view.DetailOpen&&query.Text==id.ToString()&&requests==1&&actions==0,id+" close preserves filter no item action");
 }
 var row=await Select("1009");var callback=row.GetSignalConnectionList(Button.SignalName.Pressed).Single()["callable"].AsCallable();Check(view.DetailOpen,"reopen actual known detail");current=owner with{Transport=new object()};await Frames();Check(!view.Visible&&!view.DetailOpen&&!state.IsOpen,"owner retired clears detail");callback.Call();Check(!view.DetailOpen&&requests==1&&actions==0,"captured old owner callback cannot reopen or request");
 current=new NewInventoryClientOwner(new object(),2,2,new("metadata-owner-two",2,25,2,1));state.Activate(current,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(refresh);Receive(Page(request!,entries,2));await Frames();
 await Select("opaque-metadata-item");var unknown=Description();Check(unknown.Text.Contains("原版槽位：暂无已核验资料")&&unknown.Text.Contains("原版要求资料：暂无已核验来源"),"new owner opaque row no stale metadata");Check(requests==2&&actions==0,"only two explicit reads no mutations");
 view.QueueFree();await Frames();GD.Print("METADATA_NATIVE_PASS "+checks);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
