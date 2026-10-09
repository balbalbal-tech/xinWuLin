using Godot;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 internal async Task RunFactionTravelRecoveryProbe()
 {
  string output=OS.GetEnvironment("FACTION_TRAVEL_LIVE_OUTPUT");if(output.Length==0)throw new InvalidOperationException("isolated_output_required");Directory.CreateDirectory(output);
  var cases=new List<string>();
  void Report(bool success,string error="")=>File.WriteAllText(Path.Combine(output,"travel-recovery.json"),JsonSerializer.Serialize(new{success,error,cases,scope="Actual production BusinessMain and server TCP. Headless actual Quanzhou loader and AuthResume; deliberately missing Shaolin asset. QA bypasses ONLY departure local resource preflight after asserting it blocks normal departure, to inject target load failure. No Shaolin Ready, rendered-visual or complete playable claim."},new JsonSerializerOptions{WriteIndented=true}));
  _travelLiveFailure=e=>Report(false,e.GetType().Name+":"+e.Message);
  void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);cases.Add(name);GD.Print("PASS FACTION_TRAVEL_RECOVERY "+name);}
  async Task Until(Func<bool> condition,string name,int seconds=90){var deadline=DateTime.UtcNow.AddSeconds(seconds);while(!condition()){if(DateTime.UtcNow>=deadline)throw new TimeoutException(name+";notice="+_ui.AdventureNotice+";phase="+_travelState?.Phase+";view="+_adventure.Phase);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
  string account="recover"+Guid.NewGuid().ToString("N")[..12];string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));Authenticate(account,password,true);password="";
  await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true},"catalog");
  CreateAdventureCharacter("资源恢复"+Guid.NewGuid().ToString("N")[..6],1011,"male");
  await Until(()=>_pendingAdventureCreate is null&&_adventureCreationIntent is null&&_ui.FindChild("EnterSelectedCharacter",true,false)is Button{Disabled:false},"created");
  ((Button)_ui.FindChild("EnterSelectedCharacter",true,false)!).EmitSignal(Button.SignalName.Pressed);
  await Until(()=>AdventureGameplayReady&&_travelState is{Enabled:true,Phase:"ready"}&&_adventureWorld?.Npcs.Any(n=>n.Key==FactionTravelContract.Guide)==true,"source_loaded_ready",120);
  Check(_adventure.Map?.MapId==10025&&_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch),"actual_source_map_load_bound_before_ready");
  await Until(()=>!NpcApproachForeignBusy&&_pendingStarterStory is null&&_pendingAdventureMovement is null,"initial_background_sync_idle");
  ApproachStarterNpc(FactionTravelContract.Guide);
  await Until(()=>_ui.AdventureNotice.Contains("少林资源未完整安装",StringComparison.Ordinal)&&!_travelPreflight,"missing_destination_preflight_blocked",120);
  Check(_adventureMovement?.GsMap==100&&_travelIntent is null&&_pendingTravel is null,"normal_departure_blocked_without_transfer");
  await Until(()=>!TravelForeignBusy,"source_idle");
  var source=_adventureMovement!;var connection=_connection;var oldWorld=_adventureWorld!;int? fight=_cachedBusinessState!.FightState;
  // Fault injection only: obtain the real Host menu without the already-failed local
  // asset preflight, then exercise the SAME production commit/reconnect path.
  var state=_travelState!;_travelNpcIntent=FactionTravelContract.Guide;
  SendFactionTravel(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=FactionTravelContract.Guide,Generation=state.Generation,ExpectedPlayerRevision=state.PlayerRevision,MovementSession=state.MovementSession});
  await Until(()=>_travelState?.Menu is{NpcKey:FactionTravelContract.Guide},"actual_host_menu_for_fault_injection");
  CommitFactionTravel(_travelState!.Menu!);
  await Until(()=>!ReferenceEquals(connection,_connection)&&_travelIntent is null&&_travelState is{GsMap:204,Phase:"loading",RecoveryReturnAllowed:true}&&_adventure.Phase=="failed","actual_cold_target_load_failure",120);
  Check(_adventureMovement!.GsMap==204&&_adventureMovement.Session!=source.Session,"new_physical_connection_and_movement_session");
  Check(!AdventureGameplayReady&&!CanSendAdventureMovement(AdventureMovementOp.Move)&&!QuanzhouGameplayReady,"failed_map_cannot_write_gameplay");
  Check(_travelState!.MapEpoch==_travelState.LastReceiptSha256&&_travelState.MapEpoch.Length==64,"receipt_epoch_not_operation_id");
  Check(_ui.FactionTravelOpen&&_ui.FactionTravelText.Contains("NEW临时恢复规则",StringComparison.Ordinal),"explicit_recovery_ui");
  var before=_adventureMovement;
  connection.Incoming.Enqueue(new(AdventureOp.World,WireJson.Encode(oldWorld)));_Process(0);
  Check(ReferenceEquals(before,_adventureMovement)&&_adventureWorld?.GsMap==204,"retired_connection_queue_cannot_restore_old_world");
  var targetConnection=_connection;RecoverFactionTravelReturn();
  await Until(()=>AdventureGameplayReady&&_travelState is{GsMap:100,Phase:"ready",Away:false}&&_adventure.Map?.MapId==10025&&_travelIntent is null,"strict_recovery_return_ready",120);
  Check(!ReferenceEquals(targetConnection,_connection),"recovery_return_uses_new_physical_connection");
  Check(_adventureMovement!.XQ16==source.XQ16&&_adventureMovement.YQ16==source.YQ16&&_cachedBusinessState!.FightState==fight,"recovery_return_exact_original_q16_and_fight");
  Check(_adventureWorld!.Self.Experience==oldWorld.Self.Experience&&_adventureWorld.Self.Hp==oldWorld.Self.Hp,"recovery_preserves_player_values");
  Logout();await Until(()=>!_authenticated&&!_logoutPending,"logout");Check(_travelResumeTicket.Length==0&&_travelIntent is null,"logout_drops_memory_only_ticket");
  Report(true);GD.Print($"FACTION_TRAVEL_RECOVERY_PASS checks={cases.Count}");
 }
}
