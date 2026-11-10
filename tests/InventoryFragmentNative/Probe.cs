using Godot;
using System.Collections.Immutable;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 int checks,requests;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;GD.Print("PASS "+name);}
 static string H(char c)=>new(c,64);
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static NewInventoryReadReply[] Pages(NewInventoryReadRequest q,int count,long rev,bool known=false)
 {
  var rows=Enumerable.Range(0,count).Select(i=>new NewInventoryReadRow(known?NewTrainingEquipmentProtocol.RawKey:"synthetic-new-"+i.ToString("D4"),known?1:9)).ToImmutableArray();
  var scope=new NewInventoryReadScope(q.Owner.CharacterId,q.Owner.ConnectionGeneration,q.Owner.MapId,q.Owner.MapEpoch,q.Owner.WorldRevision,rev,H((char)('a'+rev)),NewConfiguredInventoryRead.InventorySha256(rows));int n=NewConfiguredInventoryRead.PageCount(count);
  return Enumerable.Range(0,n).Select(i=>new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,q.RequestId,q.Owner,"Page","ok",scope,new(count,i,n,rows.Skip(i*64).Take(64).ToImmutableArray()))).ToArray();
 }
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=Vector2I.Zero;
   var clock=new Clock();var state=new NewConfiguredInventoryReadClientState(clock);
   var owner=new NewInventoryClientOwner(new(),1,1,new("synthetic-owner",1,25,1,1));var current=owner;
   var ingress=new NewInventoryClientIngress(owner.Transport,1,1);NewInventoryReadRequest? request=null;
   var view=new NewConfiguredSourceInventoryView();AddChild(view);view.Configure(state,()=>current,()=>{request=state.Refresh(current);requests++;},()=>{});
   state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();
   var form=Nodes(view).OfType<SourcePrefabView>().Single();Check(form.SourcePath=="Assets/Resources/RoleBagForm.prefab","actual_source_bag_form");
   var body=(VBoxContainer)view.FindChild("ReadonlyInventoryProjection",true,false);
   var status=body.GetChildren().OfType<Label>().Single();var rows=((Control)view.FindChild("ConfirmedInventoryRows",true,false)).GetChildren().OfType<Label>().Single();
   var refresh=Nodes(view).OfType<Button>().Single(b=>b.Text=="刷新（只读）");
   void Refresh(){refresh.EmitSignal(Button.SignalName.Pressed);}
   void Receive(NewInventoryReadReply p){state.Receive(ingress,current,true,NewConfiguredInventoryRead.EncodeReply(p));view.Render();}
   Refresh();await Frames();Check(requests==1&&state.Loading&&status.Text.Contains("等待分片"),"real_refresh_signal_waiting_for_fragments");
   Check(rows.Text==""&&state.Display(current) is null,"unknown_inventory_not_fabricated");Check(refresh.Disabled,"pending_read_disables_refresh");
   Receive(Pages(request!,1,1,true)[0]);await Frames();var old=state.Display(current);
   Check(status.Text.StartsWith("服务端已确认：")&&!status.Text.Contains("已收到"),"complete_initial_snapshot_has_no_pending_counter");
   Check(rows.Text.Contains("水火棍 × 1"),"real_directory_known_item_rendered");
   Refresh();await Frames();Check(requests==2&&status.Text.Contains("等待分片")&&status.Text.Contains("上次服务端确认："),"refresh_labels_retained_snapshot_as_previous");
   var update=Pages(request!,65,2);Receive(update[1]);await Frames();
   Check(status.Text.Contains("已收到 1/2 个分片")&&status.Text.Contains("完整分页验证前不确认库存"),"actual_view_shows_admitted_fragment_progress");
   Check(ReferenceEquals(state.Display(current),old)&&rows.Text.Contains("水火棍 × 1")&&!rows.Text.Contains("synthetic-new"),"partial_data_never_replaces_visible_old_inventory");
   Check(!Nodes(view).OfType<Button>().Any(b=>b.Name.ToString().StartsWith("ReadonlyItemDetails")),"partial_sync_retires_item_detail_actions");
   var rect=status.GetGlobalTransform()*new Rect2(Vector2.Zero,status.Size);Check(status.IsVisibleInTree()&&rect.Size.X>0&&rect.Size.Y>0&&GetViewport().GetVisibleRect().Grow(.5f).Encloses(rect),"progress_label_inside_actual_normal_viewport");
   Receive(update[0]);await Frames();
   Check(state.Status=="Confirmed"&&status.Text.StartsWith("服务端已确认：")&&!status.Text.Contains("已收到"),"full_validation_clears_fragment_counter");
   Check(rows.Text.Contains("synthetic-new-0000 × 9")&&!rows.Text.Contains("水火棍"),"only_complete_new_snapshot_changes_visible_rows");
   Check(requests==2&&!refresh.Disabled,"receive_does_not_auto_refresh");
   Refresh();Receive(Pages(request!,65,3)[0]);Receive(new(1,NewConfiguredInventoryRead.Mode,request!.RequestId,request.Owner,"Rejected","not_ready"));await Frames();
   Check(status.Text.Contains("同步被拒绝")&&status.Text.Contains("上次服务端确认")&&!status.Text.Contains("已收到"),"rejected_sync_clears_progress_keeps_previous_label");
   Refresh();Receive(Pages(request!,65,3)[0]);clock.Now=10000;await Frames();
   Check(state.Status=="TimedOut"&&status.Text.Contains("同步超时")&&!status.Text.Contains("已收到"),"real_view_process_timeout_clears_progress");
   Check(rows.Text.Contains("synthetic-new-0000 × 9")&&requests==4,"timeout_preserves_last_confirmed_without_auto_retry");
   Refresh();await Frames();Check(requests==5&&status.Text.Contains("等待分片")&&!status.Text.Contains("1/2"),"explicit_retry_starts_without_previous_counter");
   current=owner with{Transport=new object()};await Frames();Check(!view.Visible&&!state.IsOpen&&state.ExpectedPages is null,"owner_retirement_hides_view_and_clears_progress");
   refresh.EmitSignal(Button.SignalName.Pressed);Check(requests==5,"retired_hidden_refresh_signal_cannot_request");
   view.QueueFree();await Frames();GD.Print("INVENTORY_FRAGMENT_NATIVE PASS "+checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
