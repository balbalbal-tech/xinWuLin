using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
int checks = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; }
Packet Packet(ushort op, object value) => new(op, WireJson.Encode(value));
string token = new('a', 64), operation = new('b', 32), session = new('c', 32);
AdventureMovementState Movement(AdventureMapProfile profile, long x, long y) => new() {
 CharacterId=1,CharacterGeneration=1,PositionRevision=1,Session=session,PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,
 GsMap=profile.GsMap,ClientMap=profile.ClientMap,XQ16=x*65536,YQ16=y*65536,Position=new((float)(profile.AnchorX+.32*(x-profile.AnchorGsX)),0,(float)(profile.AnchorZ-.16*(y-profile.AnchorGsY))),
 Destination=new((float)(profile.AnchorX+.32*(x-profile.AnchorGsX)),0,(float)(profile.AnchorZ-.16*(y-profile.AnchorGsY))),Saved=true,Speed=4 };
var quanzhou=Movement(AdventureMapProfiles.Quanzhou,1607,2970); var shaolin=Movement(AdventureMapProfiles.Shaolin,1501,3328);
foreach(var movement in new[]{quanzhou,shaolin}) {
 Check(AdventureEnvelope.StateValid(movement),"valid_map");
 foreach(var changed in new[]{movement with{ClientMap=movement.ClientMap==10007?10025:10007},movement with{GsMap=999},movement with{PolicyId="wrong"},movement with{PolicyVersion=2},movement with{NavigationSha256=token},movement with{Position=movement.Position with{X=movement.Position.X+1}},movement with{XQ16=0},movement with{YQ16=6553600001},movement with{Position=new(float.NaN,0,0)},movement with{Speed=5},movement with{Destination=new(1,0,2)}})
  Check(!AdventureEnvelope.StateValid(changed),"reject_movement_mismatch");
}
var guide=new AdventureVisibleNpc(FactionTravelContract.Guide,"门派接引人","npc_10041",new(77.80000305175781f,0,53.099998474121094f),180,true,true);
var jingyuan=new AdventureVisibleNpc(FactionTravelContract.JingYuan,"净圆","npc_10048",new(73.77429962158203f,0,52.20989990234375f),180,true,true);
var xuanci=new AdventureVisibleNpc(FactionTravelContract.XuanCi,"玄慈","npc_10018",new(102.88800048828125f,0,70.89469909667969f),180,false,false);
Check(AdventureNpcAssets.NpcValid(guide,100),"guide"); Check(AdventureNpcAssets.NpcValid(jingyuan,204),"jingyuan"); Check(AdventureNpcAssets.NpcValid(xuanci,204),"xuanci");
foreach(var (npc,map) in new[]{(guide,100),(jingyuan,204),(xuanci,204)}) {
 Check(!AdventureNpcAssets.NpcValid(npc,map==100?204:100),"npc_cross_map");
 foreach(var invalid in new[]{npc with{Key="fake"},npc with{Name="fake"},npc with{ModelResource="npc_10045"},npc with{HeadingDegrees=0},npc with{Position=npc.Position with{X=npc.Position.X+.1f}}})
  Check(!AdventureNpcAssets.NpcValid(invalid,map),"npc_identity");
}
var player = new AdventurePlayerSummary {CharacterId=1,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=token};
AdventureWorldState World(AdventureMovementState move, AdventureVisibleNpc[] npcs) => new() { CharacterId=1,CharacterGeneration=1,Sequence=1,PolicyId=move.PolicyId,PolicyVersion=move.PolicyVersion,NavigationSha256=move.NavigationSha256,GsMap=move.GsMap,ClientMap=move.ClientMap,MapName=move.GsMap==100?"泉州":"少林",Saved=true,Self=player,Movement=move,Npcs=npcs};
var sw=World(shaolin,[jingyuan,xuanci]); Check(AdventureEnvelope.TryWorld(Packet(AdventureOp.World,sw),out _),"shaolin_world");
var qw=World(quanzhou,[guide]); Check(AdventureEnvelope.TryWorld(Packet(AdventureOp.World,qw),out _),"quanzhou_world");
foreach(var invalid in new[]{sw with{Movement=quanzhou},sw with{Npcs=[guide]},qw with{Npcs=[jingyuan]},sw with{Npcs=[jingyuan,jingyuan]},sw with{CharacterId=2},sw with{MapName="泉州"},sw with{Movement=shaolin with{CharacterId=2}}})
 Check(!AdventureEnvelope.TryWorld(Packet(AdventureOp.World,invalid),out _),"mixed_world_rejected");
var state=new FactionTravelState {CharacterId=1,Generation=1,PlayerRevision=1,ActorRevision=1,Enabled=true,Saved=true,Phase="loading",GsMap=204,ClientMap=10007,
 ProfileId=AdventureMapProfiles.Shaolin.Policy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.ShaolinSemanticSha256,NavigationSha256=AdventureMapProfiles.Shaolin.NavigationHash,
 MapEpoch=token,MovementSession=session,MapLoadToken=token,Away=true,JourneyId=operation,LastOperationId=operation,LastReceiptSha256=token,RecoveryReturnAllowed=true};
Check(FactionTravelEnvelope.StateValid(state),"state_loading"); Check(!FactionTravelEnvelope.StateValid(state with {MapEpoch=operation}),"operation_id_is_not_map_epoch"); Check(FactionTravelEnvelope.Matches(state,shaolin),"state_movement_pair"); Check(!FactionTravelEnvelope.Matches(state,quanzhou),"mixed_state_movement");
foreach(var invalid in new[]{state with{GsMap=100},state with{ClientMap=10025},state with{ProfileSemanticSha256=state.NavigationSha256},state with{NavigationSha256=state.ProfileSemanticSha256},state with{MapLoadToken=""},state with{Away=false},state with{JourneyId=""},state with{LastOperationId=""},state with{LastReceiptSha256=""},state with{MapEpoch="fake"},state with{MovementSession=""},state with{Enabled=false},state with{Phase="ready"},state with{QueriedOperationCommitted=true}})
 Check(!FactionTravelEnvelope.StateValid(invalid),"reject_travel_state");
var ready=state with{Phase="ready",RecoveryReturnAllowed=false,Menu=new(token,FactionTravelContract.JingYuan,FactionTravelContract.Return,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000)};
Check(FactionTravelEnvelope.StateValid(ready),"return_menu"); Check(!FactionTravelEnvelope.StateValid(ready with{Menu=ready.Menu! with{Action=FactionTravelContract.Depart}}),"wrong_menu_action");
var reply=new FactionTravelReply{RequestId=operation,RequestOpcode=FactionTravelOp.StateRequest,Accepted=true,Saved=true,State=state};
Check(FactionTravelEnvelope.TryReply(Packet(FactionTravelOp.Reply,reply with{Saved=false,State=state with{Saved=false,RecoveryReturnAllowed=false}}),out _),"unsaved_read_is_not_authority_to_write");
var validPacket=Packet(FactionTravelOp.Reply,reply); Check(FactionTravelEnvelope.TryReply(validPacket,out _),"reply_roundtrip");
var json=Encoding.UTF8.GetString(validPacket.Payload); var root=JsonNode.Parse(json)!.AsObject();
foreach(var key in root.Select(kv=>kv.Key).ToArray()) {var copy=JsonNode.Parse(json)!.AsObject();copy.Remove(key);Check(!FactionTravelEnvelope.TryReply(new(FactionTravelOp.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"missing_reply_"+key);}
Check(!FactionTravelEnvelope.TryReply(new(FactionTravelOp.Reply,Encoding.UTF8.GetBytes(json.Insert(1,"\"version\":1,"))),out _),"duplicate_reply");
var stateJson=JsonNode.Parse(json)!["state"]!.AsObject();foreach(var key in stateJson.Select(kv=>kv.Key).ToArray()) {var copy=JsonNode.Parse(json)!.AsObject();copy["state"]!.AsObject().Remove(key);Check(!FactionTravelEnvelope.TryReply(new(FactionTravelOp.Reply,Encoding.UTF8.GetBytes(copy.ToJsonString())),out _),"missing_state_"+key);}
Check(FactionTravelEnvelope.TryChanged(Packet(FactionTravelOp.Changed,new FactionTravelChanged{State=state}),out _),"changed");
Check(!FactionTravelEnvelope.TryChanged(Packet(FactionTravelOp.Changed,new FactionTravelChanged{RequestId=operation,State=state}),out _),"changed_request_id");
if(args.Length>0) {FactionTravelAssets.VerifyMap(args[0],AdventureMapProfiles.Shaolin,CancellationToken.None);FactionTravelAssets.VerifyNpcs(args[0],100,CancellationToken.None);FactionTravelAssets.VerifyNpcs(args[0],204,CancellationToken.None);checks+=3;}
Console.WriteLine($"FACTION_TRAVEL_CLIENT_PORTABLE_PASS checks={checks}");
