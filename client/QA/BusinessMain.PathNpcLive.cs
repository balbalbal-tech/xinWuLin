using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
// Actual Main TCP incoming owner and normal controller entry points only.
public partial class BusinessMain
{
 internal async Task RunPathNpcApproachLive()
 {
  string output=OS.GetEnvironment("PATH_NPC_OUTPUT");var checks=new List<string>();var visits=new List<object>();
  void Check(bool value,string label){if(!value)throw new Exception(label);checks.Add(label);GD.Print("PASS PATH_NPC "+label);}
  async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  async Task Until(Func<bool> predicate,string label,double seconds=45)
  {double end=Time.GetTicksMsec()/1000d+seconds;while(!predicate()){if(Time.GetTicksMsec()/1000d>=end)throw new TimeoutException(label+" path="+_pathClient?.Phase+" reason="+_pathClient?.Reason+" notice="+_ui.AdventureNotice);await Frame();}Check(true,label);}
  async Task Seconds(double seconds){double end=Time.GetTicksMsec()/1000d+seconds;do{await Frame();}while(Time.GetTicksMsec()/1000d<end);}
  int Sent(ushort opcode){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"trace.json")));return d.RootElement.GetProperty("events").EnumerateArray().Count(e=>e.GetProperty("opcode").GetUInt16()==opcode);}
  Authenticate("npcpath"+Guid.NewGuid().ToString("N")[..12],Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)),true);
  await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true},"registered");
  CreateAdventureCharacter("交谈"+Guid.NewGuid().ToString("N")[..6],1011,"male");
  await Until(()=>_pendingAdventureCreate is null&&_adventureCreationIntent is null&&_ui.FindChild("EnterSelectedCharacter",true,false) is Button{Disabled:false},"created");
  ((Button)_ui.FindChild("EnterSelectedCharacter",true,false)).EmitSignal(Button.SignalName.Pressed);
  await Until(()=>AdventureGameplayReady&&_inAdventure&&_adventure.IsReady&&_adventureWorld?.Npcs.Count==17&&_pendingStarterStory is null,"legacy_world_with_17_npcs",120);
  var destination=_adventureWorld!.Npcs.First(n=>n.Key=="weapons").Position;
  MoveAdventure(destination);await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:true},"legacy_move_before_path");
  StopAdventureMovement();await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Saved:true,Moving:false},"legacy_stop_before_path");
  long legacyBaseline=_adventureMovement!.LastSequence;Check(legacyBaseline>=2,"service_sequence_advanced_independently");
  PathMovementEnabledForQa=true;await Until(()=>_pathClient?.Phase==PathClientPhase.Active,"opt_in_qa_negotiated");
  await Until(()=>_pendingStarterStory is null&&!NpcApproachMutationBusy&&!_ui.ModalOpen,"npc_entry_ready");
  int opensBefore=Sent(StarterStoryOp.Open);long beforeInput=_pathClient!.LastInputSequence;
  ApproachStarterNpc("weapons");
  Check(_pathClient.LastInputSequence==beforeInput+1&&_pendingAdventureMovement is null,"normal_npc_click_sent_path_not_legacy");
  Check(_npcApproach is not null,"path_click_retains_auto_talk_intent");
  ApproachStarterNpc("weapons");Check(_pathClient.LastInputSequence==beforeInput+1,"same_pending_target_deduplicated");
  ApproachStarterNpc("city-guard");
  Check(_pathClient.LastInputSequence==beforeInput+2&&_npcApproach?.Key=="city-guard","new_target_before_arrival_owns_new_input");
  StopAdventureMovement();Check(_npcApproach is null,"stop_cancels_before_ack_or_world");
  await Until(()=>_pathClient.Authority is{Saved:true,Moving:false}&&_pendingStarterStory is null,"stop_confirmed");await Seconds(.3);
  Check(Sent(StarterStoryOp.Open)==opensBefore,"late_stop_ack_world_never_opens_old_target");
  var unavailable=_adventureWorld.Npcs.Where(n=>!n.InteractionImplemented).Select(n=>new{npc=n.Key,reason="InteractionImplemented=false from actual Host"}).ToArray();
  foreach(var disabled in unavailable)
  {
   long input=_pathClient.LastInputSequence;int opens=Sent(StarterStoryOp.Open);ApproachStarterNpc(disabled.npc);
   Check(_npcApproach is null&&_pathClient.LastInputSequence==input&&Sent(StarterStoryOp.Open)==opens,"unavailable_npc_respected_"+disabled.npc);
  }
  var targets=new HashSet<string>(_adventureWorld.Npcs.Where(n=>n.InteractionImplemented).Select(n=>n.Key));int expectedMenus=targets.Count;
  // Actual walking and menu opens only. No quest, purchase or travel action is selected.
  while(targets.Count>0)
  {
   var npc=_adventureWorld.Npcs.Where(n=>targets.Contains(n.Key)).OrderBy(n=>Vec3.Distance(n.Position,_adventureMovement!.Position)).First();
   await Until(()=>_pendingStarterStory is null&&!NpcApproachMutationBusy&&!_ui.ModalOpen,"ready_"+npc.Key);
   ApproachStarterNpc(npc.Key);
   await Until(()=>_starterStoryReply?.Menu?.NpcKey==npc.Key&&_pendingStarterStory is null,"auto_menu_"+npc.Key,90);
   Check(_npcApproach is null&&_adventureMovement is{Saved:true,Moving:false},"saved_one_shot_arrival_"+npc.Key);
   visits.Add(new{npc=npc.Key,pathInput=_pathClient.LastInputSequence,serviceSequence=_adventureMovement!.LastSequence,revision=_adventureMovement.PositionRevision,level=_cachedBusinessState!.Level,offers=_starterStoryReply!.Menu!.Tasks.Select(t=>new{t.TaskId,t.CanAccept,t.CanFinish,t.AcceptCode,t.FinishCode}).ToArray()});
   CloseStarterStory();targets.Remove(npc.Key);
  }
  Check(visits.Count==expectedMenus&&visits.Count+unavailable.Length==17,"all_17_advertised_capabilities_respected");
  Check(Sent(StarterStoryOp.Accept)==0&&Sent(StarterStoryOp.Finish)==0,"no_automatic_quest_transaction");
  Check(_adventureMovement!.LastSequence>_pathClient.LastInputSequence,"actual_service_sequence_never_assumed_equal_to_input");
  Logout();await Until(()=>!_authenticated&&!_logoutPending,"normal_logout");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks=checks.Count,labels=checks,visits,unavailable,scope="real BusinessMain receive loop/controller input, actual enabled-source Host path, all advertised available NPC menus and explicit unavailable capabilities; no direct incoming injection, no automatic quest or travel transaction, headless"},new JsonSerializerOptions{WriteIndented=true}));
  File.WriteAllText(Path.Combine(output,"stop"),"complete");GD.Print("PATH_NPC_PASS checks="+checks.Count);
 }
}
