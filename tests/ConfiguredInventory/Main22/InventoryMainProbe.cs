using Godot;
using Jianxia2.Client.World;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class InventoryMainProbe:Node
{
 private NewConfiguredWorldMain main=null!;private SubViewport viewport=null!;private string output="",wire="";private long started;private readonly List<string> checks=[];private readonly List<object> observations=[];
 private static T Field<T>(object o,string name)=>(T)(o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)??throw new InvalidDataException("field_missing:"+name));
 private static T? Maybe<T>(object o,string name)where T:class=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)as T;
 private T Read<T>(string name)=>Field<T>(main,name);
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private void Record(object row){observations.Add(row);File.AppendAllText(Path.Combine(output,"observations.jsonl"),JsonSerializer.Serialize(row)+"\n");}
 private async Task Frames(int n=3){for(int i=0;i<n;i++){if(System.Environment.TickCount64-started>90000)throw new TimeoutException("bag_main_90s");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
 private async Task Until(Func<bool> condition){while(!condition())await Frames(1);}
 private static Rect2 Rect(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 private async Task Click(Vector2 point,Func<Vector2>? reproject=null){viewport.PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);await Frames();if(reproject is not null)point=reproject();viewport.PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 private static NewInventoryReadSnapshot Snapshot(NewConfiguredInventoryReadClientState state)=>Field<NewInventoryReadSnapshot>(state,"snapshot");
 private void RecordSnapshot(string stage,NewConfiguredInventoryReadClientState state){var s=Snapshot(state);Record(new{stage,s.Scope.CharacterId,s.Scope.ConnectionGeneration,s.Scope.MapId,s.Scope.MapEpoch,s.Scope.WorldRevision,s.Scope.StoreRevision,s.Scope.AggregateSha256,s.Scope.InventorySha256,entries=s.Entries.Length,requestSequence=Field<long>(state,"sequence")});}
 public override async void _Ready()
 {
  started=System.Environment.TickCount64;output=OS.GetEnvironment("BAG_MAIN_OUTPUT");wire=OS.GetEnvironment("BAG_MAIN_WIRE");
  try
  {
   if(output==""||wire==""||!File.Exists(wire))throw new InvalidDataException("actual_output_wire_required");
   Check(typeof(NewConfiguredSourceInventoryView).Assembly.ManifestModule.ModuleVersionId.ToString()=="f2ce353a-bd01-491b-8454-7202d26c330b","actual_client16bd_mvid");Check(typeof(NewConfiguredInventoryRead).Assembly.ManifestModule.ModuleVersionId.ToString()=="be2b56b4-dd05-4ff0-9dbf-817b81b53eed","actual_shared9fc_mvid");
   viewport=new SubViewport{Size=new Vector2I(1440,900),OwnWorld3D=true,GuiDisableInput=false,HandleInputLocally=true};AddChild(viewport);var business=new BusinessMain();viewport.AddChild(business);main=business.GetChildren().OfType<NewConfiguredWorldMain>().Single();Check(main.IsInsideTree(),"actual_business_main_routes_world");
   await Until(()=>Maybe<NewConfiguredWorldPosition>(main,"position") is not null&&Read<bool>("ready")&&Read<bool>("inventoryNegotiated")&&Read<NewAll31CombatClientState>("all31Client").Ready);await Frames(6);
   var state=Read<NewConfiguredInventoryReadClientState>("inventoryState");var hud=Read<NewConfiguredSourceHudView>("sourceHud");var hudSource=hud.GetChildren().OfType<SourcePrefabView>().Single();var bag=hudSource.Component<Button>("$bagBtn")!;await Until(()=>hud.IsVisibleInTree()&&bag.IsVisibleInTree()&&!bag.Disabled);
   var position=Read<NewConfiguredWorldPosition>("position");Check(position.ClientMapId==1&&Read<bool>("inventoryNegotiated"),"explicit_inventory_join_fresh_map1");Check(!state.IsOpen&&Maybe<NewInventoryReadSnapshot>(state,"snapshot") is null,"before_open_not_fabricated_empty");Check(!bag.Disabled&&bag.IsVisibleInTree(),"original_hud_bag_button_admitted");
   await Click(Rect(bag).GetCenter());await Until(()=>state.IsOpen&&state.Status=="Confirmed"&&!state.Loading);var view=Read<NewConfiguredSourceInventoryView>("inventoryView");var source=view.GetChildren().OfType<SourcePrefabView>().Single();Check(view.IsVisibleInTree()&&source.SourceNodeCount==273,"actual_hud_click_opens_original_bag273");
   var first=Snapshot(state);var owner=Field<NewInventoryClientOwner>(state,"opened");Check(first.Entries.IsEmpty,"actual_complete_server_inventory_empty");Check(first.Scope.CharacterId==owner.Source.CharacterId&&first.Scope.ConnectionGeneration==owner.Source.ConnectionGeneration&&first.Scope.MapId==owner.Source.MapId&&first.Scope.MapEpoch==owner.Source.MapEpoch&&first.Scope.WorldRevision<=owner.Source.WorldRevision,"snapshot_matches_current_authenticated_owner");
   var status=Field<Label>(view,"status");Check(status.Text.Contains("服务端已确认：背包为空")&&!status.Text.Contains("上次"),"actual_ui_confirmed_empty_not_unknown");RecordSnapshot("first-confirmed",state);
   long sequence=Field<long>(state,"sequence");await Click(Rect(Field<Button>(view,"refresh")).GetCenter());await Until(()=>Field<long>(state,"sequence")>sequence&&state.Status=="Confirmed"&&!state.Loading);var repeated=Snapshot(state);Check(repeated.Entries.IsEmpty&&repeated.Scope.InventorySha256==first.Scope.InventorySha256,"actual_refresh_new_request_same_empty_inventory");Check(repeated.Scope.StoreRevision==first.Scope.StoreRevision&&repeated.Scope.AggregateSha256==first.Scope.AggregateSha256,"readonly_refresh_no_root_mutation");RecordSnapshot("refreshed-confirmed",state);
   var close=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")!;await Click(Rect(close).GetCenter());await Until(()=>!state.IsOpen&&!view.Visible);Check(Maybe<NewInventoryReadSnapshot>(state,"snapshot") is null,"original_close_retires_snapshot");await Until(()=>hud.IsVisibleInTree()&&!bag.Disabled);Check(hud.IsVisibleInTree(),"close_restores_source_hud");
   var before=Read<NewConfiguredWorldPosition>("position");var camera=Read<Camera3D>("camera");var presentation=Read<NewConfiguredWorldPresentation>("presentation");var map=Read<MapLoader>("map");var registry=Read<NewAll31ClientMapRegistry>("all31MapRegistry");var target=registry.Candidates[100013186];double dx=target.X-before.X,dz=target.Z-before.Z,d=Math.Sqrt(dx*dx+dz*dz);
   Vector2 GroundPoint()
   {
    var attempts=new List<object>();
    foreach(double angle in new[]{0d,Math.PI/4,-Math.PI/4,Math.PI/2,-Math.PI/2,Math.PI})foreach(double step in new[]{1.5,1.25,1,.75})
    {
     double gx=before.X+(dx*Math.Cos(angle)-dz*Math.Sin(angle))/d*step,gz=before.Z+(dx*Math.Sin(angle)+dz*Math.Cos(angle))/d*step;
     var screen=camera.UnprojectPosition(new Vector3((float)gx,0,(float)-gz));bool inside=viewport.GetVisibleRect().Grow(-40).HasPoint(screen);bool native=map.IsWalkableSegment(new Vector2((float)before.X,(float)before.Z),new Vector2((float)gx,(float)gz));
     string portalKey="";uint npcId=0,monsterId=0;bool portal=inside&&presentation.TryPickPortal(camera,screen,out portalKey);bool npc=inside&&presentation.TryPickNpc(camera,screen,out npcId);bool monster=inside&&presentation.TryPickAll31Monster(camera,screen,out monsterId);
     var blockedSource=Read<List<NewConfiguredEntityState>>("roster").Where(e=>e.Entity.EntityId==npcId||e.Entity.EntityId==monsterId).Select(e=>new{e.Entity.EntityId,e.Entity.SourceId,e.Entity.PrototypeId,e.Entity.X,e.Entity.Y,e.Entity.Z,e.Generation,e.Alive}).ToArray();
     attempts.Add(new{step,angle,gx,gz,screenX=screen.X,screenY=screen.Y,inside,native,portal,portalKey,npc,npcId,monster,monsterId,blockedSource});
     if(inside&&native&&!portal&&!npc&&!monster){Record(new{stage="ground-picker-candidates",selected=true,attempts});return screen;}
    }
    Record(new{stage="ground-picker-candidates",selected=false,attempts});throw new InvalidDataException("bag_no_actual_clear_native_ground_candidate");
   }
   long marker=GroundMoveWireObservation.ReadComplete(GroundMoveWireObservation.ReadSharedFile(wire),long.MaxValue,0,0).LastSequence;Record(new{stage="after-close-ground-before",before.X,before.Z,before.Revision,before.MapEpoch,wireSequence=marker});await Click(GroundPoint(),GroundPoint);ObservedGroundMove? issued=null;await Until(()=>{issued=GroundMoveWireObservation.ReadComplete(GroundMoveWireObservation.ReadSharedFile(wire),marker,before.MapEpoch,before.Revision).Move;return issued is not null;});
   await Until(()=>{var now=Read<NewConfiguredWorldPosition>("position");return now.Revision>before.Revision&&now.MapEpoch==before.MapEpoch&&GroundMoveWireObservation.AtEndpoint(now.X,now.Z,issued!);});long stable=System.Environment.TickCount64;var settled=Read<NewConfiguredWorldPosition>("position");await Until(()=>{var now=Read<NewConfiguredWorldPosition>("position");if(!GroundMoveWireObservation.AtEndpoint(now.X,now.Z,issued!)||Math.Pow(now.X-settled.X,2)+Math.Pow(now.Z-settled.Z,2)>.001*.001){settled=now;stable=System.Environment.TickCount64;}return System.Environment.TickCount64-stable>=200;});position=Read<NewConfiguredWorldPosition>("position");Check(Math.Sqrt(Math.Pow(position.X-before.X,2)+Math.Pow(position.Z-before.Z,2))>.1,"closed_bag_restores_real_ground_movement");Check(GroundMoveWireObservation.AtEndpoint(position.X,position.Z,issued!),"world_reaches_actual_observed_endpoint");Record(new{stage="after-close-ground-terminal",position.X,position.Z,position.Revision,position.MapEpoch,issued!.Sequence,targetX=issued.X,targetZ=issued.Z});
   sequence=Field<long>(state,"sequence");await Until(()=>hud.IsVisibleInTree()&&!bag.Disabled);await Click(Rect(bag).GetCenter());await Until(()=>state.IsOpen&&state.Status=="Confirmed"&&Field<long>(state,"sequence")>sequence);var reopened=Snapshot(state);Check(reopened.Entries.IsEmpty&&reopened.Scope.InventorySha256==first.Scope.InventorySha256,"reopen_new_request_preserves_empty_inventory");Check(reopened.Scope.WorldRevision==position.Revision&&reopened.Scope.MapEpoch==position.MapEpoch,"reopen_bound_to_new_world_revision");Check(reopened.Scope.StoreRevision>first.Scope.StoreRevision&&reopened.Scope.AggregateSha256!=first.Scope.AggregateSha256,"movement_root_changed_not_inventory_read");RecordSnapshot("reopened-after-movement",state);
   viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=true},true);viewport.PushInput(new InputEventKey{Keycode=Key.Escape,Pressed=false},true);await Until(()=>!state.IsOpen&&!view.Visible);Check(!state.IsOpen&&!view.Visible,"escape_closes_inventory_main");Check(!Read<NewAll31CombatClientState>("all31Client").AttackPending,"no_pending_attack_after_inventory_flow");Check(!Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported"))||!Directory.EnumerateFiles(ProjectSettings.GlobalizePath("res://.godot/imported"),"*.ctex",SearchOption.AllDirectories).Any(),"actual_main_ui_without_ctex_cache");
   File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,observations,scope="Actual Main native headless input/server snapshot. Independent wire/root audit required. No controlled snapshots/raster/Windows."}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,observations,error=e.ToString()}));GetTree().Quit(1);}
 }
}
