using System.Collections;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
QaEnvironment.Initialize(args[0],Path.Combine(args[0],"server-business/Online/CombatTestItems/Resources"));
using var f=new Fixture(args[1],true);var h=new HostDispatch(f,args[0]);int nonce=1,checks=0;
void Check(bool v,string m){if(!v)throw new Exception(m);Console.WriteLine("PASS "+m);checks++;}
CombatTestActionRequest Request(string action){var v=h.Service.View(f.Caller)!;return new(){RequestId=(nonce++).ToString("x32"),OperationId=nonce.ToString("x32"),Action=action,Generation=1,ExpectedActorRevision=v.ActorRevision,ExpectedPlayerRevision=v.PlayerRevision,ExpectedTestRevision=v.Revision,MenuToken=v.MenuToken,MovementSession=h.Session};}
CombatTestReply Command(string action,Func<CombatTestActionRequest,CombatTestActionRequest>? change=null){if(CombatTestService.RequiresNpc(action))Check(h.Send(CombatTestOp.Open,new CombatTestOpenRequest{RequestId=(nonce++).ToString("x32"),MovementSession=h.Session}).Accepted,"real Open "+action);var q=Request(action);if(change is not null)q=change(q);var reply=h.Send(CombatTestOp.Command,q);Check(reply.Accepted&&reply.Saved,"real Host command "+action+" "+reply.Code);Check((string)HostDispatch.Get(h.Host,"_combatTestMovementSession")! == "","scoped session restored");f.Clock.Advance(2000);return reply;}
Command("level-60");Command("learn-all-skills");
var before=h.Skills("before-profile");Check(before.Accepted&&CombatTestSkillSyncCodec.Decode(before.Data,before.Count).Single(x=>x.SkillId==35).ExecutionKind=="test-proxy-single-impact","real Host skill stream before activation proxy");
h.Send(CombatTestOp.Open,new CombatTestOpenRequest{RequestId=(nonce++).ToString("x32"),MovementSession=h.Session});var activate=Request(CombatTestSourcePrimaryPolicy.Action);
string stable=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);
var wrongSession=h.Send(CombatTestOp.Command,activate with{MovementSession="wrong"});Check(!wrongSession.Accepted&&wrongSession.Code=="combat_test_movement_session_stale","real Host wrong scoped movement rejects activation");
var selected=(IDictionary)HostDispatch.Get(h.Host,"_selected")!;selected[(uint)1]=2L;var wrongOwner=h.Send(CombatTestOp.Command,activate);selected[(uint)1]=1L;Check(!wrongOwner.Accepted,"real Host replaced selected owner rejects activation");
Check(stable==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json),"unauthorized activation leaves state unchanged");
var activated=h.Send(CombatTestOp.Command,activate);Check(activated.Accepted&&activated.Saved&&f.Store.State.Gameplay.Actors[1].Potential==0,"real Host activates and allocates once");
var after=h.Skills("after-profile");var decoded=CombatTestSkillSyncCodec.Decode(after.Data,after.Count);Check(after.Accepted&&after.ContentSha256!=before.ContentSha256&&decoded.Count(x=>x.ExecutionKind==CombatTestSourcePrimaryPolicy.ExecutionKind)==6&&decoded.Single(x=>x.SkillId==2376).ExecutionKind=="test-proxy-single-impact","real Host publishes six cap7 and 2376 proxy");
Command("grant-equipment");var glove=f.Store.State.AdventurePlayers[1].Inventory.Items.Values.First(x=>x.Genre==0&&x.Detail==0);
Command("equip",q=>q with{ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2});
Command("travel-out",q=>q with{TargetMap=105});h.Ready();
var combat=f.Store.State.CombatTestWorld!.Players[1].Combat!;var target=combat.Monsters.Values.First(x=>x.Hp>0);var movement=h.Movement.State(1,1)!;var dest=CombatTestMapProfile.Project(target.Position);
var move=h.Movement.Move(1,1,new(){CharacterId=1,CharacterGeneration=1,Session=movement.Session,Sequence=movement.LastSequence+1,PolicyId=movement.PolicyId,PolicyVersion=movement.PolicyVersion,TargetX=dest.X,TargetZ=dest.Z});Check(move.Accepted,"real movement to live field target");
for(int i=0;i<2000&&h.Movement.State(1,1)!.Moving;i++){f.Clock.Advance(100);h.Movement.Tick(new HashSet<uint>{1});}Check(h.Movement.Checkpoint()&&!h.Movement.State(1,1)!.Moving,"movement checkpoint");
var cast=Request("cast-skill") with{SkillId=35,SkillLevel=1,CombatEpoch=combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
int mana=f.Store.State.CombatTestWorld.Players[1].Resources.Mana;var wrongCast=h.Send(CombatTestOp.Command,cast with{MovementSession="wrong"});Check(!wrongCast.Accepted&&f.Store.State.CombatTestWorld.Players[1].Resources.Mana==mana,"real Host unauthorized cast spends nothing");
var result=h.Send(CombatTestOp.Command,cast);Check(result.Accepted&&result.Saved,"real Host cast accepted "+result.Code);
var accepted=f.Store.State.CombatTestWorld.Players[1].Combat!.Resolutions.Last();Check(accepted.SourcePrimary is not null&&f.Store.State.CombatTestWorld.Players[1].Resources.Mana==mana-1,"real Host source stamp and one NEW MP transaction");
var replay=h.Send(CombatTestOp.Command,cast);Check(replay.Accepted&&replay.WasReplay&&f.Store.State.CombatTestWorld.Players[1].Resources.Mana==mana-1,"real Host cast replay idempotent");
f.Store.Dispose();using(var cold=QaEnvironment.OpenStore(args[1],true)){BusinessStore.Validate(cold.State);Check(cold.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Last().SourcePrimary is not null,"Host-produced stamp cold validates");}
Console.WriteLine("PASS "+checks+" real Host dispatcher/authority/scoped-session checks; in-memory seeded peer/ticket/selection, no login transport, listener or GUI.");
