using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
// Explicit peripheral spies, NOT authenticated networking or complete Main. Frozen partial is compiled whole.
public partial class NewConfiguredWorldMain:Node
{
 private sealed record Options(bool PreparedStrikeEnabled);
 private sealed class Hud {internal bool NavigationMenuOpen;}
 private sealed record Life(long LifeSequence);
 private sealed class LifeOwner {internal Life? State=new(1);}
 private sealed record Position(uint ClientMapId,long MapEpoch,long Revision);
 private sealed record Lease(bool CanDrain,int Generation);
 private sealed class Transport
 {
  internal int ReceiveGeneration=1;internal bool FailWrite;
  internal readonly List<NewPreparedStrikeRouteRequest> Writes=[];
  internal Lease CaptureReceiveLease()=>new(true,ReceiveGeneration);
  internal Task SendAsync(ushort code,NewPreparedStrikeRouteRequest request)
  {if(code!=NewConfiguredPreparedStrikeRouteProtocol.Request)throw new Exception("wrong opcode");Writes.Add(request);return FailWrite?Task.FromException(new IOException("fixture unconfirmed write")):Task.CompletedTask;}
 }
 private Options? options=new(true);private Hud? sourceHud=new();private readonly LifeOwner ordinaryLife=new();private Transport connection=new();private readonly List<Transport> transports=[];
 private bool OrdinaryLifeWorldCurrent=true,OrdinaryPlayerLifeAllowsAction=true,BasicAttackModalOpen;
 private int generation=1;private string ordinaryLifeCharacter="native-fixture";private long ordinaryLifeServerGeneration=2;
 private Position? position=new(3,1,1);private NewAll31ClientScope? all31Scope;
 private readonly NewAll31CombatClientState all31Client=new();private readonly TimeProvider combatClock=TimeProvider.System;private long combatPendingAt;
 private double FieldAiNow;private readonly Label status=new();
 private NewAll31ClientMapRegistry registry=null!;private NewConfiguredAll31HealthRow[] rows=[];
 private bool selected=true,poseCurrent=true,moving,npcPending;internal int Handled,Failed,CancelledIntent,Results;
 internal bool Pending=>all31Client.AttackPending;internal bool CombatReady=>all31Client.Ready;internal bool Unknown=>preparedClient.Unknown;
 internal int Writes=>transports.Sum(t=>t.Writes.Count);internal NewPreparedStrikeRouteRequest Last=>connection.Writes[^1];
 internal string Message=>status.Text;
 public override void _Ready(){AddChild(status);}
 public override void _UnhandledInput(InputEvent input){if(HandlePreparedStrikeShortcut(input))Handled++;}
 internal void Initialize()
 {
  SourceIdentity.Verify();transports.Add(connection);
  registry=new(All31Registry.LoadFile("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world/all31-monster-registry.v1.json"),3);
  string instance=new('a',32);all31Scope=new(1,3,1000003,1,1,instance);rows=registry.Candidates.Values.OrderBy(r=>r.EntityId).Select(r=>new NewConfiguredAll31HealthRow(r.EntityId,1,$"{instance}:{r.EntityId}:1",1,100,100)).ToArray();
  all31Client.Bind(all31Scope,registry,rows.Select(r=>new NewAll31InitialLife(r.EntityId,1,true)));PublishHealth(0,new string('b',64));
  TickPreparedStrike();var open=Last;AcceptPreparedStrike(new(open.RequestId,true,"Opened",PreparedOwner!.Scope,null));
 }
 internal void PublishHealth(long revision,string checkpoint)
 {
  string instance=all31Client.InstanceId;var snapshot=new NewConfiguredAll31HealthSnapshot(1,3,1000003,1,1,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,checkpoint,rows);int pages=(rows.Length+31)/32;
  for(int i=0;i<pages;i++)all31Client.AcceptHealth(all31Scope!,new(1,3,1000003,1,1,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,checkpoint,NewConfiguredAll31CombatProtocol.Hash(snapshot),i,pages,rows.Length,rows.Skip(i*32).Take(32).ToArray()));
 }
 private bool TryResolveBasicAttackTarget(out uint id){id=rows[0].EntityId;return selected;}
 private bool BasicAttackInputAllowed(uint id)=>new NewConfiguredBasicAttackGate(true,true,true,OrdinaryPlayerLifeAllowsAction,OrdinaryLifeWorldCurrent,registry.Candidates.ContainsKey(id),all31Client.Ready,GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit,moving,BasicAttackModalOpen,npcPending,poseCurrent).Allows;
 private bool RuntimeAttackPose(uint id,out long? revision){revision=poseCurrent?1:null;return poseCurrent;}
 private void CancelClickAttack()=>CancelledIntent++;
 private void AcceptAll31Result(NewConfiguredAll31AttackResult result){if(all31Client.AcceptResult(all31Scope!,result))Results++;}
 private void Fail(string reason){Failed++;status.Text=reason;} // Record only: unknown remains observable; never emulate successful reconnect.
 internal void Modal(bool b)=>BasicAttackModalOpen=b;internal void Menu(bool b)=>sourceHud!.NavigationMenuOpen=b;
 internal void Enabled(bool b)=>options=new(b);internal void Selected(bool b)=>selected=b;internal void Moving(bool b)=>moving=b;internal void NpcPending(bool b)=>npcPending=b;
 internal void Pose(bool b)=>poseCurrent=b;internal void Alive(bool b)=>OrdinaryPlayerLifeAllowsAction=b;internal void World(bool b)=>OrdinaryLifeWorldCurrent=b;
 private NewPreparedStrikeStart? issued;
 internal void ConfirmPreparing(){issued=Last.Start!;AcceptPreparedStrike(new(Last.RequestId,true,"Preparing",issued.Scope,State("Preparing","Preparing")));}
 private NewPreparedStrikeState State(string phase,string code,NewConfiguredAll31AttackResult? result=null)=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,issued!.Scope,issued.PreparationSequence,issued.Attack.RequestSequence,phase,code,phase=="Preparing"?300:0,result);
 internal void ConfirmCancel(){AcceptPreparedStrike(new(Last.RequestId,true,"Cancelled",issued!.Scope,State("Cancelled","Cancelled:explicit")));}
 internal void ConfirmCommitted()
 {var r=issued!.Attack;var result=new NewConfiguredAll31AttackResult(1,r.RequestSequence,3,1,1,"Committed",issued.Scope.CombatInstanceId,1,new string('c',64));AcceptPreparedStrike(new(0,true,"Committed",issued.Scope,State("Committed","Committed",result)));}
 internal void CommitHealth(){rows[0]=rows[0] with{Hp=75,TargetRevision=2};PublishHealth(1,new string('c',64));}
 internal void UnknownOutcome(){preparedClient.MarkUnconfirmed();}
 internal void UnconfirmedWrite()=>connection.FailWrite=true;
 internal void TickAt(double time){FieldAiNow=time;TickPreparedStrike();}
 internal void ReplaceOwner(string kind){switch(kind){case "transport":connection=new();transports.Add(connection);break;case "local":generation++;break;case "receive":connection.ReceiveGeneration++;break;case "life":ordinaryLife.State=new(2);break;case "epoch":position=position! with{MapEpoch=2};break;case "map":position=position! with{ClientMapId=9};break;}}
 internal void Retire(){RetirePreparedStrike();}
}
