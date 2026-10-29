using Godot;
using System.Reflection;
using System.Collections.Immutable;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
// Only startup/tick/network lifecycle are suppressed. Actual product _Input and
// _UnhandledInput execute, with a test-only UI reference and controlled read state.
public partial class InventoryInputOnlyMain:NewConfiguredWorldMain
{
 public override void _Ready(){}
 public override void _Process(double delta){}
 public override void _Notification(int what){}
 public override void _ExitTree(){((IDisposable)typeof(NewConfiguredWorldMain).GetField("connection",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(this)!).Dispose();}
}
public partial class InventoryDetailsProbe:Node
{
 private List<string> checks=[];private SubViewport viewport=null!;private string output="";private int worldClicks;
 private const BindingFlags Hidden=BindingFlags.NonPublic|BindingFlags.Instance;
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 private async Task Click(Vector2 at){viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,Pressed=true,ButtonIndex=MouseButton.Left},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,Pressed=false,ButtonIndex=MouseButton.Left},true);await Frames();}
 private Task Click(Control b)=>Click((b.GetGlobalTransform()*new Rect2(Vector2.Zero,b.Size)).GetCenter());
 private async Task Escape(){viewport.PushInput(new InputEventKey{Pressed=true,Keycode=Key.Escape},true);await Frames();viewport.PushInput(new InputEventKey{Pressed=false,Keycode=Key.Escape},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("INVENTORY_DETAILS_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceInventoryView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("INVENTORY_DETAILS_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewInventoryReadSnapshot).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("INVENTORY_DETAILS_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true};AddChild(viewport);var main=new InventoryInputOnlyMain();viewport.AddChild(main);var canvas=new CanvasLayer();viewport.AddChild(canvas);
   var world=new ColorRect{Color=Colors.DarkSlateGray,MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(world);world.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);world.GuiInput+=e=>{if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left})worldClicks++;};
   var state=(NewConfiguredInventoryReadClientState)typeof(NewConfiguredWorldMain).GetField("inventoryState",Hidden)!.GetValue(main)!;
   var transport=new object();NewInventoryClientOwner? owner=new(transport,1,1,new("controlled-item-owner",1,1,1,1));int closed=0;NewInventoryReadRequest? pending=null;
   var view=new NewConfiguredSourceInventoryView();canvas.AddChild(view);view.Configure(state,()=>owner,()=>pending=state.Refresh(owner!),()=>closed++);
   typeof(NewConfiguredWorldMain).GetField("inventoryView",Hidden)!.SetValue(main,view);
   var bag=view.GetChildren().OfType<SourcePrefabView>().Single();
   Button Row(int i)=>Nodes(view).OfType<Button>().Single(b=>b.Name=="ReadonlyItemDetails"+i);
   SourcePrefabView Tip()=>view.GetChildren().OfType<SourcePrefabView>().Single(x=>!ReferenceEquals(x,bag));
   void Deliver(int quantity,long rev)
   {
    pending=state.Loading?pending:state.Refresh(owner!);var entries=ImmutableArray.Create(new NewInventoryReadRow("NEW-mobile-item-v1:31509",quantity),new NewInventoryReadRow("opaque[color=red]未知[/color]",int.MaxValue));
    var scope=new NewInventoryReadScope(owner!.Source.CharacterId,1,1,1,1,rev,new string((char)('a'+rev),64),NewConfiguredInventoryRead.InventorySha256(entries));
    var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,pending!.RequestId,pending.Owner,"Page","ok",scope,new(entries.Length,0,1,entries));
    if(!state.Receive(new(transport,1,1),owner,true,NewConfiguredInventoryRead.EncodeReply(reply)))throw new InvalidDataException("controlled_complete_rejected");view.Render();
   }
   state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();Check(!Nodes(view).OfType<Button>().Any(x=>x.Name.ToString().StartsWith("ReadonlyItemDetails"))&&!view.DetailOpen,"unknown_snapshot_has_no_item_details");
   Deliver(1000,1);await Frames();var held=state.Display(owner)!;Check(Row(0).IsVisibleInTree()&&Row(1).IsVisibleInTree()&&held.Entries.Length==2,"complete_snapshot_exposes_only_its_two_rows");
   await Click(Row(0));var tip=Tip();Check(view.DetailOpen&&tip.SourceNodeCount==44&&!bag.Visible&&tip.Component<Label>("$itemName")!.Text=="兔尾"&&tip.Component<Label>("$itemCount_Bag")!.Text=="1000"&&tip.Component<Label>("$itemStack")!.Text=="999","real_known_row_opens_original_itemtips_with_source_fields");
   Check(!tip.Object("$btnGrid?")!.Visible&&!tip.Object("$priceObj")!.Visible&&tip.Buttons().Where(x=>!x.Button.Disabled).Select(x=>x.Name).SequenceEqual(new[]{"$closeBg"}),"original_tip_has_only_close_not_item_actions");
   int before=worldClicks;await Click(new Vector2(30,870));Check(!view.DetailOpen&&bag.IsVisibleInTree()&&ReferenceEquals(held,state.Display(owner))&&worldClicks==before,"original_close_background_returns_same_bag_without_world_click");
   await Click(Row(1));tip=Tip();Check(tip.Component<Label>("$itemName")!.GetClass()=="Label"&&tip.Component<Label>("$itemName")!.Text=="opaque[color=red]未知[/color]"&&tip.Component<Label>("$itemCount_Bag")!.Text==int.MaxValue.ToString()&&Nodes(tip).OfType<Control>().Single(x=>x.Name=="ReadonlyItemDetailText").GetChildren().OfType<Label>().Single().Text.Contains("未映射库存键"),"unknown_detail_preserves_literal_key_and_exact_quantity");
   await Escape();Check(!view.DetailOpen&&state.IsOpen&&bag.IsVisibleInTree(),"actual_main_first_escape_returns_to_bag");
   await Escape();Check(!state.IsOpen&&!view.Visible&&closed==1,"actual_main_second_escape_closes_inventory");
   state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();Deliver(1001,2);await Frames();var stale=Row(0);Deliver(1002,3);stale.EmitSignal(BaseButton.SignalName.Pressed);Check(!view.DetailOpen,"old_row_callback_rejects_replaced_confirmed_snapshot");await Frames();
   await Click(Row(0));Check(Tip().Component<Label>("$itemCount_Bag")!.Text=="1002","new_snapshot_click_uses_new_confirmed_quantity");
   pending=state.Refresh(owner!);view.Render();Check(!view.DetailOpen&&state.Loading&&bag.Visible,"refresh_retires_detail_without_claiming_new_data");
   Deliver(1003,4);await Frames();await Click(Row(0));var old=Row(0);owner=owner! with{Source=owner.Source with{CharacterId="replacement-character"}};old.EmitSignal(BaseButton.SignalName.Pressed);view.Render();Check(!view.DetailOpen&&!state.IsOpen&&!view.Visible,"owner_replacement_retires_detail_and_rejects_old_row");
   await Click(new Vector2(30,870));Check(worldClicks==before+1,"retired_modal_restores_world_input");
   view.QueueFree();main.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Controlled complete inventory snapshot + actual original tip/input-only Main Escape; no server item grant/network/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
