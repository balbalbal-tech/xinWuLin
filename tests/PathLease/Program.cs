using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
OnlineState Seed()
{
    var state = new OnlineState { NextCharacterId = 2 };
    state.Characters[1] = new(1, "movement-test", "步行回归", AdventureInitialPolicy.ProvenanceKind,
        AdventureInitialPolicy.Provenance, []);
    state.AdventurePlayers[1] = AdventureInitialPolicy.NewPlayer(1, DateTimeOffset.UnixEpoch, 1011, "male");
    state.Accounts["movement-test"] = new() { Username = "movement-test", Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) };
    string nonce = new('a', 64);
    state.AdventureCreations[AdventureInitialPolicy.CreationKey("movement-test", nonce)] = new()
    {
        Account = "movement-test", NonceSha256 = nonce, RequestSha256 = AdventureInitialPolicy.RequestDigest("步行回归", 1011, "male"),
        Name = "步行回归", CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male",
        PolicyId = AdventureInitialPolicy.Id, PolicySha256 = AdventureInitialPolicy.Sha256, CreatedUtc = DateTimeOffset.UnixEpoch
    };
    var position = state.AdventurePlayers[1].Position;
    state.Gameplay.Actors[1] = new()
    {
        Id = 1, Generation = 1, Revision = 1, Map = position.Map, X = position.ScriptX, Y = position.ScriptY,
        Level = 1, Potential = 0, Skills = [], Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
        Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    return state;
}


string root=Path.GetFullPath(args[0]);var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
int checks=0;void Check(bool b,string name){checks++;if(!b)throw new Exception(name);}
var state=Seed();var clock=new Clock();var movement=new AdventureMovementService(state,nav,()=>{},_=>null,clock);var bound=movement.Bind(1,10);string semantics=new('a',64);
PathNegotiate Request()=>new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),RequestedMode=PathMovementLimits.Mode,Binding=new(){CharacterId=1,Generation=1,Session=bound.Session,WorldEpoch="",GsMap=100,ClientMap=10025,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=semantics}};
var handler=new AdventurePathHandler(movement,semantics,true,clock);var request=Request();var negotiated=handler.Negotiate(1,10,request);var fence=new PathMovementSessionFence(request);Check(fence.ApplyNegotiation(negotiated),"negotiate");
var heartbeat=new PathHeartbeat{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=negotiated.Binding,LastAcknowledgedServerSequence=0,LastInputSequence=0};
var ack=handler.Heartbeat(1,10,heartbeat);Check(PathMovementCodec.DecodeServerUpdate(PathMovementCodec.Encode(ack)) is PathHeartbeatAck,"ack_codec");Check(fence.Apply(ack)&&fence.Disposition==PathUpdateDisposition.AuthorityOnly,"ack_not_motion");
Check(!fence.Apply(ack),"duplicate_ack_rejected");bool direction=false;try{PathMovementCodec.DecodeClientCommand(PathMovementCodec.Encode(ack));}catch(InvalidDataException){direction=true;}Check(direction,"client_cannot_supply_ack");
clock.Advance(4999);Check(!handler.Expired(1,10),"lease_before_boundary");clock.Advance(1);Check(handler.Expired(1,10),"lease_exact_boundary");bool expiredHeartbeat=false;try{handler.Heartbeat(1,10,heartbeat);}catch(InvalidOperationException e){expiredHeartbeat=e.Message=="path_lease_expired";}Check(expiredHeartbeat&&handler.Expired(1,10),"late_heartbeat_cannot_resurrect_before_sweep");var reset=handler.Reset(1,10,"path_lease_expired")!;
Check(PathMovementCodec.DecodeServerUpdate(PathMovementCodec.Encode(reset)) is PathReset,"reset_codec");Check(fence.Apply(reset)&&!fence.Enabled&&fence.Disposition==PathUpdateDisposition.ResetRequired,"reset_disables");Check(!fence.Apply(reset),"repeat_reset_rejected");
request=Request();var negotiated2=handler.Negotiate(1,10,request);var fence2=new PathMovementSessionFence(request);Check(fence2.ApplyNegotiation(negotiated2)&&negotiated2.Binding.WorldEpoch!=negotiated.Binding.WorldEpoch,"new_epoch");Check(!fence2.Apply(reset),"old_reset_cannot_disable_new_epoch");
bool stale=false;try{handler.Heartbeat(1,10,heartbeat);}catch(InvalidOperationException){stale=true;}Check(stale,"old_heartbeat_denied");Check(!handler.Poll(1,10).MustReset,"old_heartbeat_did_not_destroy_new_session");
var target=AdventureNavigation.Npcs.Single(n=>n.Key=="li-feng-shou").Position;
var intent=new PathIntent{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=negotiated2.Binding,InputSequence=1,LastAcknowledgedServerSequence=0,Destination=new(){X=target.X,Z=target.Z}};
var approved=(PathAccepted)handler.Intent(1,10,intent);Check(approved.Cursor.Moving,"route_accepted");
Check(fence2.Register(intent)&&fence2.Apply(approved),"route_registered_in_fence");var firstPoint=approved.Points[0];
approved.Points[0]=new(){X=99999,Z=99999};Check(handler.Poll(1,10).Correction is not null,"handler_owns_defensive_route_copy");
var exposed=fence2.AuthorityRoute!;exposed.Points[0]=new(){X=-99999,Z=-99999};Check(fence2.AuthorityRoute!.Points[0]==firstPoint,"fence_getter_and_setter_defensive_copies");Check(movement.State(1,10)!.Moving,"active_before_renegotiate");request=Request();var negotiated3=handler.Negotiate(1,10,request);Check(negotiated3.Enabled&&!movement.State(1,10)!.Moving&&negotiated3.Binding.WorldEpoch!=negotiated2.Binding.WorldEpoch,"active_renegotiation_stops_and_rekeys");
state.AdventurePlayers[1].Hp=0;Check(handler.Poll(1,10).MustReset,"idle_death");reset=handler.Reset(1,10,"path_authority_changed")!;Check(reset.Cursor is{Moving:false},"dead_reset_not_moving");Check(!handler.Negotiate(1,10,Request()).Enabled,"dead_cannot_negotiate");
// Legacy sequence exhaustion cannot keep an unattended route alive at reset.
var exhaustedState=Seed();var exhaustedMove=new AdventureMovementService(exhaustedState,nav,()=>{},_=>null,clock);var exhaustedBound=exhaustedMove.Bind(1,20);
var exhaustedHandler=new AdventurePathHandler(exhaustedMove,semantics,true,clock);
var exhaustedRequest=Request() with{Binding=Request().Binding with{Session=exhaustedBound.Session}};
Check(exhaustedHandler.Negotiate(1,20,exhaustedRequest).Enabled,"exhaustion_negotiated");
Check(exhaustedMove.Move(1,20,new(){Version=1,RequestId=Guid.NewGuid().ToString("N"),CharacterId=1,CharacterGeneration=1,Session=exhaustedBound.Session,
 PolicyId=exhaustedBound.PolicyId,PolicyVersion=exhaustedBound.PolicyVersion,Sequence=long.MaxValue-1,TargetX=target.X,TargetZ=target.Z}).Accepted,"legacy_max_sequence_accepted");
var atExhaustion=exhaustedState.AdventurePlayers[1].Position;
var exhaustionReset=exhaustedHandler.Reset(1,20,"path_authority_changed","malformed-id")!;
Check(PathMovementCodec.DecodeServerUpdate(PathMovementCodec.Encode(exhaustionReset))is PathReset,"malformed_command_id_cannot_break_reset_encoding");
Check(exhaustionReset.Cursor is{Saved:true,Moving:false}&&exhaustedState.AdventurePlayers[1].Position==atExhaustion,"sequence_exhaustion_revoke_no_position_write");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,scope="shared lifecycle codec/fence and canonical service lease"}));
sealed class Clock:TimeProvider{long stamp;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>stamp;public void Advance(long ms)=>stamp+=ms;}
