using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
// Test only: no direct Session invalidation, incoming packet or latch injection.
public partial class BusinessMain
{
 internal async Task RunPathResyncPoseAcceptance()
 {
  string output=OS.GetEnvironment("PATH_RESYNC_OUTPUT");var checks=new List<string>();var frames=new List<object>();
  void Check(bool value,string label){if(!value)throw new Exception(label);checks.Add(label);GD.Print("PASS PATH_RESYNC "+label);}
  async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  async Task Until(Func<bool> predicate,string label,double seconds=40)
  {double end=Time.GetTicksMsec()/1000d+seconds;while(!predicate()){if(Time.GetTicksMsec()/1000d>=end)throw new TimeoutException(label+" phase="+_pathClient?.Phase+" reason="+_pathClient?.Reason);await Frame();}Check(true,label);}
  async Task Seconds(double seconds){double end=Time.GetTicksMsec()/1000d+seconds;do{await Frame();}while(Time.GetTicksMsec()/1000d<end);}
  string user="pose"+Guid.NewGuid().ToString("N")[..12],password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
  Authenticate(user,password,true);await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true},"registered");
  CreateAdventureCharacter("恢复"+Guid.NewGuid().ToString("N")[..6],1011,"male");
  await Until(()=>_pendingAdventureCreate is null&&_adventureCreationIntent is null&&_ui.FindChild("EnterSelectedCharacter",true,false) is Button{Disabled:false},"created");
  ((Button)_ui.FindChild("EnterSelectedCharacter",true,false)).EmitSignal(Button.SignalName.Pressed);
  await Until(()=>_inAdventure&&_adventure.IsReady&&_pathClient?.Phase==PathClientPhase.Active,"main_active",120);
  var session=_pathClient!;string originalEpoch=session.Binding!.WorldEpoch;var socket=_connection;
  // Same real target as the established route test, selected through normal Move.
  var target=_adventureWorld!.Npcs.First(n=>n.Key=="weapons").Position;
  MoveAdventure(target);await Until(()=>session.LastInputSequence>0&&session.Authority is{Moving:true}&&_adventureMovement is{Moving:true},"path_and_legacy_authority_are_moving");
  using var control=new GameConnection();Check(await control.ConnectAsync("127.0.0.1",_port),"control_connected");
  async Task Control(ushort op,Versioned value,string id)
  {await control.SendAsync(op,value with{RequestId=id});await Until(()=>{while(control.Incoming.TryDequeue(out var p))if(p.Json<Versioned>().RequestId==id)return true;return false;},"control_"+id);}
  await Control(Op.AuthLogin,new AuthRequest{Username=user,Password=password},Guid.NewGuid().ToString("N"));
  var held=_adventure.Player!.Position;int violations=0,ownerViolations=0,cameraViolations=0,heldFrames=0;bool watching=true;
  var observer=new ResyncFrameObserver{ProcessPriority=200,Observe=()=>
  {
   if(!watching||_adventure.Player is not{} player)return;
   bool recovery=session.Phase!=PathClientPhase.Active;
   if(session.Phase==PathClientPhase.Active&&session.Binding?.WorldEpoch==originalEpoch)held=player.Position;
   if(recovery){heldFrames++;if(player.Position.DistanceTo(held)>1e-6)violations++;}
   if(player.ResyncMotionOwnersForQa()!=1)ownerViolations++;
   var camera=player.GetParent().GetChildren().OfType<Camera3D>().Single();
   if(camera.Position.X!=player.Position.X||camera.Position.Z!=player.Position.Z)cameraViolations++;
   frames.Add(new{frame=Engine.GetProcessFrames(),phase=session.Phase.ToString(),recovery=session.Recovery.ToString(),epoch=session.Binding?.WorldEpoch,x=player.Position.X,z=player.Position.Z,clip=player.CurrentClip,recoveryHeld=recovery});
  }};AddChild(observer);
  await Control(Op.Ping,new EmptyRequest(),"pose_expire_lease");
  await Until(()=>File.Exists(Path.Combine(output,"paused")),"actual_post_reset_world_write_paused");
  await Until(()=>session.Phase==PathClientPhase.NeedsAuthority&&session.Recovery==PathClientRecovery.FreshAuthority,"real_server_lease_reset_enters_fresh_authority",8);
  Check(!PathConnectionFaulted&&ReferenceEquals(socket,_connection),"ordinary_resync_does_not_require_new_socket");
  await Seconds(.35);
  // Persist red evidence before failing, and release the writer in either case.
  File.WriteAllText(Path.Combine(output,"release"),"resume_real_fifo");
  File.WriteAllText(Path.Combine(output,"held-result.json"),JsonSerializer.Serialize(new{violations,ownerViolations,cameraViolations,heldFrames,heldX=held.X,heldZ=held.Z,frames},new JsonSerializerOptions{WriteIndented=true}));
  Check(violations==0,"recovery_keeps_presented_pose_no_stale_snapshot_jump");
  await Until(()=>session.Phase==PathClientPhase.Active&&session.Binding?.WorldEpoch!=originalEpoch,"fresh_saved_world_and_new_epoch_release_hold",45);
  watching=false;
  Check(violations==0&&ownerViolations==0&&cameraViolations==0,"all_recovery_frames_single_owner_and_same_frame_camera");
  Check(ReferenceEquals(socket,_connection)&&!PathConnectionFaulted,"same_socket_normal_recovery_is_live");
  var before=_adventure.Player!.Position;var next=_adventureWorld!.Npcs.First(n=>n.Key=="yesou").Position;
  MoveAdventure(next);await Until(()=>_adventure.Player!.Position.DistanceTo(before)>.01,"new_user_route_moves_after_recovery");
  StopAdventureMovement();await Until(()=>session.Authority is{Saved:true,Moving:false},"normal_stop_after_recovery");
  Logout();await Until(()=>!_authenticated&&!_logoutPending,"normal_logout_after_resync");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks=checks.Count,labels=checks,violations,ownerViolations,cameraViolations,heldFrames,frames},new JsonSerializerOptions{WriteIndented=true}));
  File.WriteAllText(Path.Combine(output,"stop"),"complete");GD.Print("PATH_RESYNC_PASS checks="+checks.Count);
 }
}
internal sealed partial class ResyncFrameObserver:Node{internal Action? Observe;public override void _Process(double delta)=>Observe?.Invoke();}
